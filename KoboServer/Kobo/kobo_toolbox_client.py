from koboextractor import KoboExtractor
import pandas as pd
import numpy as np
from typing import Dict, List, Tuple, Any, Optional, TypedDict
from requests.exceptions import RequestException
from .form_info import FormInfo
from .submission_result import SubmissionResult

class MappingInfo(TypedDict):
    """A type definition for the structure of the label mapping."""
    label: str
    type: str  # 'select_one' or 'select_multiple'
    choices: Dict[str, str]
    group: Optional[str]

class KoboToolboxClient:
    """A comprehensive client for interacting with KoboToolbox API using kobo-extractor."""

    def __init__(self, url: str, token: str, api_version: int = 2):
        self.base_url = url.rstrip('/')
        self.api_url = f"{self.base_url}/api/v{api_version}"
        self.token = token
        try:
            self.kobo = KoboExtractor(token, self.api_url)
        except RequestException as e:
            raise ConnectionError(f"Failed to initialize KoboToolbox client: {str(e)}")
        except Exception as e:
            raise RuntimeError(f"An unexpected error occurred during client initialization: {str(e)}")

    def get_all_forms(self) -> List[FormInfo]:
        """
        Fetch all forms (assets) with pagination metadata.
        Args:
            start: Starting index for pagination (optional).
            limit: Maximum number of forms to return (optional, max 30000).
        Returns:
            Tuple of (list of forms, pagination metadata with count, next, previous).
        """
        try:
            assets = self.kobo.list_assets()
            return [
                        FormInfo(
                            uid=asset.get('uid'),
                            name=asset.get('name'),
                            metadata=asset
                        )
                        for asset in assets.get('results', [])
                    ]
        except RequestException as e:
            raise RuntimeError(f"Network error while fetching forms: {str(e)}")
        except Exception as e:
            raise RuntimeError(f"An unexpected error occurred while fetching forms: {str(e)}")

    def get_form_details(self, form_uid: str) -> Dict[str, Any]:
        """
        Fetch details for a specific form.
        """
        if not form_uid or not isinstance(form_uid, str):
            raise ValueError("form_uid must be a non-empty string")
        try:
            asset = self.kobo.get_asset(form_uid)
            return asset
        except RequestException as e:
            raise RuntimeError(f"Network error while fetching form details: {str(e)}")
        except Exception as e:
            raise RuntimeError(f"An unexpected error occurred while fetching form details: {str(e)}")

    def _create_label_mapping(self, form_asset: Dict[str, Any]) -> Dict[str, MappingInfo]:
        """
        Creates a mapping from question names to their choice labels.
        """
        mapping: Dict[str, MappingInfo] = {}
        try:
            content = form_asset.get('content', {})
            survey = content.get('survey', [])
            choices = content.get('choices', [])
            
            choice_map: Dict[str, Dict[str, str]] = {}
            for choice in choices:
                list_name = choice.get('list_name')
                if list_name and choice.get('name') and choice.get('label'):
                    if list_name not in choice_map:
                        choice_map[list_name] = {}
                    label = choice.get('label', [None])[0] or choice.get('name')
                    choice_map[list_name][choice.get('name')] = label

            for question in survey:
                question_type = question.get('type', '')
                if question_type in ['begin_group', 'end_group', 'begin_repeat', 'end_repeat']:
                    continue
                question_name = question.get('$xpath') or question.get('name')
                if not question_name:
                    continue
                question_label = question.get('label', [question_name])[0] or question_name
                
                group_name = None
                if question_name:
                    parts = [p for p in question_name.split('/') if p]
                    if len(parts) > 1:
                        group_name = '/'.join(parts[:-1])
                
                question_choices = {}
                if question_type in ['select_one', 'select_multiple']:
                    list_name = question.get('select_from_list_name')
                    if list_name in choice_map:
                        question_choices = choice_map[list_name]
                
                mapping[question_name] = {
                    "label": question_label,
                    "type": question_type,
                    "choices": question_choices,
                    "group": group_name
                }
            return mapping
        except (KeyError, IndexError) as e:
            raise RuntimeError(f"Error creating label mapping from form asset: {str(e)}")

    def _map_answers_to_labels(self, form_uid: str, submissions_df: pd.DataFrame) -> pd.DataFrame:
        """
        Maps coded answers in a DataFrame to their human-readable labels, handling select_multiple.
        """
        try:
            form_details = self.get_form_details(form_uid)
            # Create a mapping from choice list names to their options
            choice_map = {}
            for choice in form_details.get('content', {}).get('choices', []):
                list_name = choice.get('list_name')
                if list_name not in choice_map:
                    choice_map[list_name] = {}
                label = choice.get('label', [None])[0] or choice.get('name')
                choice_map[list_name][choice.get('name')] = label

            # Create a mapping from question names to their choice maps
            question_map = {}
            for question in form_details.get('content', {}).get('survey', []):
                q_type = question.get('type')
                if q_type in ['select_one', 'select_multiple']:
                    list_name = question.get('select_from_list_name')
                    question_name = question.get('$xpath') or question.get('name')
                    question_label = question.get('label', [question_name])[0] or question_name
                    if list_name in choice_map and question_name:
                        question_map[question_name] = {
                            'choices': choice_map[list_name],
                            'type': q_type,
                            'label': question_label
                        }

            # Apply the mapping to the DataFrame
            df_labeled = submissions_df.copy()
            column_rename_map = {}
            for col, mapping in question_map.items():
                if col in df_labeled.columns:
                    if mapping['type'] == 'select_multiple':
                        def map_multiple(value):
                            if pd.isna(value) or not isinstance(value, str) or not value.strip():
                                return None
                            codes = value.split(' ')
                            labels = [mapping['choices'].get(code, code) for code in codes if code]
                            return ', '.join(labels) if labels else None
                        df_labeled[col] = df_labeled[col].apply(map_multiple)
                    else:
                        df_labeled[col] = df_labeled[col].apply(
                            lambda x: mapping['choices'].get(x, x) if isinstance(x, str) else x
                        )
                    column_rename_map[col] = mapping['label']
            
            df_labeled.rename(columns=column_rename_map, inplace=True)
            return df_labeled.replace([np.nan, float('inf'), float('-inf')], None)
        except Exception as e:
            print(f"An error occurred while mapping answers: {str(e)}")
            return submissions_df.replace([np.nan, float('inf'), float('-inf')], None)

    def _get_repeat_groups(self, form_details: Dict[str, Any]) -> List[str]:
        """
        Identify repeat groups in the form structure.
        """
        repeat_groups = []
        try:
            survey = form_details.get('content', {}).get('survey', [])
            for question in survey:
                if question.get('type') == 'begin_repeat':
                    question_name = question.get('$xpath') or question.get('name')
                    if question_name:
                        repeat_groups.append(question_name)
            return repeat_groups
        except Exception as e:
            print(f"Error identifying repeat groups: {str(e)}")
            return []

    def get_submissions(self, form_uid: str, use_labels: bool = True) -> pd.DataFrame:
        """
        Fetch all submissions for a form.
        Args:
            form_uid: Unique ID of the form.
            use_labels: Whether to use question labels instead of names.
        Returns:
            DataFrame of submissions with NaN/inf replaced by None.
        """
        if not form_uid or not isinstance(form_uid, str):
            raise ValueError("form_uid must be a non-empty string")
        try:
            data = self.kobo.get_data(form_uid).get('results', [])
            if not data:
                return pd.DataFrame()
            df = pd.json_normalize(data)
            if use_labels:
                df = self._map_answers_to_labels(form_uid, df)
            else:
                df = df.replace([np.nan, float('inf'), float('-inf')], None)
            return df
        except RequestException as e:
            raise RuntimeError(f"Network error while fetching submissions: {str(e)}")
        except Exception as e:
            raise RuntimeError(f"An unexpected error occurred while fetching submissions: {str(e)}")

    def get_submissions_with_repeats(self, form_uid: str, use_labels: bool = True) -> Tuple[pd.DataFrame, Dict[str, pd.DataFrame]]:
        """
        Fetch all submissions including repeat groups.
        Args:
            form_uid: Unique ID of the form.
            use_labels: Whether to use question labels instead of names.
        Returns:
            Tuple of (main DataFrame, dictionary of repeat group DataFrames) with NaN/inf replaced by None.
        """
        if not form_uid or not isinstance(form_uid, str):
            raise ValueError("form_uid must be a non-empty string")
        try:
            data = self.kobo.get_data(form_uid).get('results', [])
            if not data:
                return pd.DataFrame(), {}
            form_details = self.get_form_details(form_uid)
            repeat_groups = self._get_repeat_groups(form_details)
            main_data = []
            repeat_data = {group: [] for group in repeat_groups}
            for submission in data:
                main_row = {k: v for k, v in submission.items() if not any(k.startswith(group) for group in repeat_groups)}
                main_data.append(main_row)
                for group in repeat_groups:
                    if group in submission:
                        for repeat_entry in submission.get(group, []):
                            repeat_entry['_parent_id'] = submission.get('_id')
                            repeat_data[group].append(repeat_entry)
            main_df = pd.json_normalize(main_data)
            repeat_dfs = {k: pd.json_normalize(v) for k, v in repeat_data.items()}
            if use_labels:
                main_df = self._map_answers_to_labels(form_uid, main_df)
                repeat_dfs = {k: self._map_answers_to_labels(form_uid, df) for k, df in repeat_dfs.items()}
            else:
                main_df = main_df.replace([np.nan, float('inf'), float('-inf')], None)
                repeat_dfs = {k: df.replace([np.nan, float('inf'), float('-inf')], None) for k, df in repeat_dfs.items()}
            return main_df, repeat_dfs
        except RequestException as e:
            raise RuntimeError(f"Network error while fetching submissions with repeats: {str(e)}")
        except Exception as e:
            raise RuntimeError(f"An unexpected error occurred while fetching submissions with repeats: {str(e)}")

    def get_joined_submissions(self, form_uid: str, use_labels: bool = True) -> pd.DataFrame:
        """
        Fetch all submissions with repeat groups joined into a single DataFrame.
        Args:
            form_uid: Unique ID of the form.
            use_labels: Whether to use question labels instead of names.
        Returns:
            DataFrame with joined submissions with NaN/inf replaced by None.
        """
        main_df, repeat_dfs = self.get_submissions_with_repeats(form_uid, use_labels)
        if main_df.empty:
            return pd.DataFrame()
        for group, df in repeat_dfs.items():
            if not df.empty:
                main_df = main_df.merge(df, how='left', left_on='_id', right_on='_parent_id', suffixes=('', f'_{group}'))
        return main_df

    def get_form_data_as_csv(self, form_uid: str, use_labels: bool = True) -> str:
        """
        Fetch all form data as CSV string.
        Args:
            form_uid: Unique ID of the form.
            use_labels: Whether to use question labels instead of names.
        Returns:
            CSV string with NaN/inf replaced by empty string.
        """
        df = self.get_submissions(form_uid, use_labels)
        df = df.replace([np.nan, float('inf'), float('-inf')], '')
        return df.to_csv(index=False)

    def export_form_data_to_excel(self, form_uid: str, file_path: str, use_labels: bool = True) -> None:
        """
        Export all form data to an Excel file.
        Args:
            form_uid: Unique ID of the form.
            file_path: Path to save the Excel file.
            use_labels: Whether to use question labels instead of names.
        """
        df = self.get_submissions(form_uid, use_labels)
        df = df.replace([np.nan, float('inf'), float('-inf')], '')
        df.to_excel(file_path, index=False)