import pandas as pd
import numpy as np
import yaml
import json
import re
from pathlib import Path
from typing import Dict, Any, List, Optional

def run_stage_1_data_cleaning(
    raw_csv_path: str,
    xlsform_path: str,
    output_dir: str,
    rules_yaml_path: Optional[str] = None,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs the first stage of the analysis pipeline: data cleaning and validation.

    This function reads raw survey data, applies validation rules derived from an
    XLSForm, cleans the data, and saves the cleaned dataset along with several
    metadata files.

    Args:
        raw_csv_path (str): Path to the raw survey data CSV file (e.g., "data/MEAL_Survey_Grouped_answers_XML.csv").
        xlsform_path (str): Path to the XLSForm Excel file (e.g., "data/MEAL_Survey_Grouped.xlsx").
        output_dir (str): Directory where all output files will be saved.
        rules_yaml_path (Optional[str]): Path to a pre-existing rules YAML file. If not provided,
                                         a new file will be generated from the XLSForm.
        config (Optional[Dict[str, Any]]): A dictionary for configuration parameters.
                                            Supported keys:
                                            - "missing_token" (str, default: "missing")
                                            - "validity_threshold" (float, default: 0.95)
                                            - "meta_keep" (List[str], default: ["_id", "_submission_time"])

    Returns:
        Dict[str, Any]: A dictionary containing the cleaned DataFrame and paths to the generated files.
                        Keys: "cleaned_dataframe", "parquet_path", "csv_path",
                              "dq_report_path", "label_lookup_path", "rules_snapshot_path".
    """
    # 1. SETUP: Default configuration and paths
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 1: Data Cleaning and Validation --- 🚀")

    # Use provided config or set defaults
    if config is None:
        config = {}
    
    # Use default values for any missing configuration keys
    default_config = {
        "missing_token": "missing",
        "validity_threshold": 0.95,
        "meta_keep": ["_id", "_submission_time"]
    }
    config = {**default_config, **config}

    # Convert string paths to Path objects for robustness
    p_raw_csv = Path(raw_csv_path)
    p_xlsform = Path(xlsform_path)
    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    
    # Determine the path for the rules file
    if rules_yaml_path:
        p_rules_yaml = Path(rules_yaml_path)
    else:
        # Create a default path if none is provided
        p_rules_yaml_dir = Path("rules")
        p_rules_yaml_dir.mkdir(exist_ok=True)
        p_rules_yaml = p_rules_yaml_dir / f"{p_raw_csv.stem}_rules.yaml"


    # 2. LOAD & PREPARE RAW DATA
    # --------------------------------------------------------------------------
    print(f"Reading raw data from: {p_raw_csv}")
    df_raw = pd.read_csv(
        p_raw_csv,
        sep=";",  # Kobo uses ";" when labels contain commas
        dtype=str,
        low_memory=False
    )

    def strip_group(col: str) -> str:
        """Removes the group prefix from a column name, e.g., 'group/question' -> 'question'."""
        return col.split("/")[-1] if "/" in col else col

    print(df_raw.columns)

    # Create a copy with simplified column names ('group/question' -> 'question')
    df_raw_just_question = df_raw.copy()
    df_raw_just_question.rename(
        columns={c: strip_group(c) for c in df_raw_just_question.columns},
        inplace=True
    )
    print("Simplified column names by stripping group prefixes.")
    print(df_raw_just_question.columns)

    # 3. BUILD OR LOAD VALIDATION RULES
    # --------------------------------------------------------------------------
    def build_rules_from_xlsform_codes(xls_path: Path) -> dict:
        """Parses an XLSForm to generate validation rules for select_one and select_multiple questions."""
        xl = pd.ExcelFile(xls_path)
        survey = pd.read_excel(xl, "survey")
        choices = pd.read_excel(xl, "choices")
        choice_map = (
            choices.groupby("list_name")["name"]
            .apply(lambda s: [str(c) for c in s])
            .to_dict()
        )
        rules = {"questions": {}}
        for _, row in survey.iterrows():
            if not isinstance(row["type"], str):
                continue
            if row["type"].startswith("select_one "):
                lst, qname = row["type"].split()[1], row["name"]
                codes = choice_map.get(lst, [])
                is_all_int = all(re.fullmatch(r"-?\d+", c) for c in codes)
                rules["questions"][qname] = {
                    "allowed_codes": codes,
                    "dtype": "int" if is_all_int else "category",
                }
            elif row["type"].startswith("select_multiple "):
                lst, qname = row["type"].split()[1], row["name"]
                codes = choice_map.get(lst, [])
                rules["questions"][qname] = {
                    "allowed_codes": codes,
                    "dtype": "multi",
                }
        return rules

    if p_rules_yaml.exists():
        print(f"✅ Using existing rule file: {p_rules_yaml}")
        rules = yaml.safe_load(p_rules_yaml.read_text(encoding="utf-8"))
    else:
        print(f"🔧 No rule file found. Generating from XLSForm: {p_xlsform}")
        rules = build_rules_from_xlsform_codes(p_xlsform)
        p_rules_yaml.write_text(
            yaml.safe_dump(rules, allow_unicode=True, sort_keys=False),
            encoding="utf-8"
        )
        print(f"📄 Draft rules written to: {p_rules_yaml}")

    # Save a snapshot of the rules to the output directory for this run
    rules_snapshot_path = p_out_dir / "rules_snapshot.yaml"
    rules_snapshot_path.write_text(
        yaml.safe_dump(rules, allow_unicode=True, sort_keys=False),
        encoding="utf-8"
    )
    print(f"📄 Rules snapshot saved to: {rules_snapshot_path}")


    # 4. VALIDATE, CLEAN, AND TYPE-CAST DATA
    # --------------------------------------------------------------------------
    print("Applying validation rules and cleaning data...")
    df_clean = df_raw_just_question.copy()
    invalid_cells = total_cells = 0
    print(df_clean.columns)
    print(config["meta_keep"])
    print(list(rules["questions"]))
    # Prune columns: keep metadata and columns defined in the rules
    df_clean = df_clean[config["meta_keep"] + list(rules["questions"])]

    for col, spec in rules["questions"].items():
        if col not in df_clean.columns:
            continue

        allowed = set(spec["allowed_codes"])
        total_cells += len(df_clean)

        dtype = spec.get("dtype", "category")
        if dtype == "int":
            data = pd.to_numeric(df_clean[col], errors="coerce").astype("Int64")
            bad = ~data.isin({int(a) for a in allowed}) | data.isna()
            invalid_cells += bad.sum()
            df_clean.loc[bad, col] = pd.NA
            df_clean.loc[~bad, col] = data[~bad]
            # Use a smaller int type to save memory if possible
            df_clean[col] = pd.to_numeric(df_clean[col], downcast='integer')

        elif dtype == "category":
            data = df_clean[col].astype(str).str.strip()
            bad = ~data.isin(allowed) | (data == "")
            invalid_cells += bad.sum()
            df_clean.loc[bad, col] = config["missing_token"]
            df_clean.loc[~bad, col] = data[~bad]
            cats = allowed.union({config["missing_token"]})
            df_clean[col] = pd.Categorical(df_clean[col], categories=sorted(list(cats)))

        elif dtype == "multi":
            def _validate_multi(cell: str):
                if pd.isna(cell) or cell == "":
                    return np.nan
                tokens = str(cell).split()
                return cell if all(t in allowed for t in tokens) else np.nan
            
            original_nas = df_clean[col].isna().sum()
            df_clean[col] = df_clean[col].apply(_validate_multi)
            invalid_cells += (df_clean[col].isna().sum() - original_nas)

        else:
            raise ValueError(f"Unknown dtype in rules for column '{col}': {dtype}")

    print(f"Validation complete. Invalid cells: {invalid_cells:,} / {total_cells:,} ({invalid_cells/total_cells:.2%})")


    # 5. GENERATE DATA QUALITY REPORT AND METADATA
    # --------------------------------------------------------------------------
    # Data Quality (DQ) report
    dq = {
        "survey_id": p_raw_csv.stem,
        "n_rows_in": len(df_raw_just_question),
        "n_rows_out": len(df_clean),
        "n_cols_in": len(df_raw_just_question.columns),
        "n_cols_out": len(df_clean.columns),
        "invalid_cell_pct": invalid_cells / total_cells,
        "row_valid_frac": 1 - (df_clean.eq(config["missing_token"]).sum(axis=1) / df_clean.shape[1]).mean(),
        "validity_threshold": config["validity_threshold"],
    }
    dq["dataset_pass"] = dq["row_valid_frac"] >= dq["validity_threshold"]

    # Label lookup map from XLSForm
    xl_file = pd.ExcelFile(p_xlsform)
    choices = pd.read_excel(xl_file, "choices")[["list_name", "name", "label::Arabic"]]
    label_map = (
        choices.groupby("list_name")
        .apply(lambda d: dict(zip(d["name"].astype(str), d["label::Arabic"])))
        .to_dict()
    )
    label_lookup_path = p_out_dir / "label_lookup.json"
    label_lookup_path.write_text(json.dumps(label_map, ensure_ascii=False, indent=2), encoding='utf-8')


    # 6. SAVE OUTPUTS AND RETURN
    # --------------------------------------------------------------------------
    # Ensure column names are unique before saving
    def make_unique(cols: List[str]) -> List[str]:
        seen, new_cols = {}, []
        for c in cols:
            if c in seen:
                seen[c] += 1
                new_cols.append(f"{c}_{seen[c]}")
            else:
                seen[c] = 0
                new_cols.append(c)
        return new_cols
    df_clean.columns = make_unique(df_clean.columns)

    # Save cleaned data
    parq_path = p_out_dir / f"clean_{dq['survey_id']}.parquet"
    csv_path = p_out_dir / f"clean_{dq['survey_id']}.csv"
    df_clean.to_parquet(parq_path, index=False)
    df_clean.to_csv(csv_path, index=False, encoding="utf-8-sig")

    # Save DQ report
    dq_jsonable = {k: (v.item() if hasattr(v, 'item') else v) for k, v in dq.items()}
    dq_report_path = p_out_dir / "dq_report.json"
    with open(dq_report_path, "w", encoding="utf-8") as f:
        json.dump(dq_jsonable, f, indent=2, ensure_ascii=False)

    print("\n✔ Stage 1 Outputs:")
    print(f"  - Parquet saved → {parq_path}")
    print(f"  - CSV saved     → {csv_path}")
    print(f"  - QA report     → {dq_report_path}")
    print(f"  - Label lookup  → {label_lookup_path}")
    print(f"  - Rules snapshot→ {rules_snapshot_path}")
    print("\n🏁 --- Stage 1 Complete --- 🏁")

    return {
        "cleaned_dataframe": df_clean,
        "parquet_path": str(parq_path),
        "csv_path": str(csv_path),
        "dq_report_path": str(dq_report_path),
        "label_lookup_path": str(label_lookup_path),
        "rules_snapshot_path": str(rules_snapshot_path),
    }