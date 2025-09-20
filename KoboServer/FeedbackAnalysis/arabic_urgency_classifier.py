from typing import List
import numpy as np
import pandas as pd

try:
    from snorkel.labeling import labeling_function, LabelingFunction
    SNORKEL_AVAILABLE = True
except ImportError:
    print("Snorkel not available.")
    SNORKEL_AVAILABLE = False


class ArabicUrgencyClassifier:
    """
    Classifies Arabic negative feedback into urgent/non-urgent categories
    using weak supervision and Arabic-specific preprocessing
    """

    def __init__(self):
        self.ABSTAIN = -1
        self.NON_URGENT = 0
        self.URGENT = 1

        # Arabic urgency keywords
        self.urgent_keywords = {
            'immediate': ['فوراً', 'فورا', 'حالاً', 'حالا', 'عاجل', 'طارئ', 'مستعجل', 'سريع', 'بسرعة'],
            'severity': ['كارثة', 'فضيحة', 'مصيبة', 'سيء جداً', 'سيء جدا', 'فظيع', 'مروع', 'غير مقبول'],
            'demands': ['يجب', 'لازم', 'ضروري', 'مطلوب', 'أريد', 'أطلب', 'أتوقع'],
            'problems': ['مشكلة كبيرة', 'خطأ فادح', 'عطل', 'تعطل', 'لا يعمل', 'معطل', 'خراب'],
            'emotions': ['غاضب', 'زعلان', 'متضايق', 'منزعج', 'مستاء', 'محبط']
        }

        self.non_urgent_keywords = {
            'mild': ['بسيط', 'بسيطة', 'صغير', 'صغيرة', 'عادي', 'مش مهم', 'مو مهم'],
            'suggestions': ['اقتراح', 'رأي', 'رأيي', 'أفضل', 'يمكن', 'ممكن', 'لو سمحت'],
            'future': ['في المستقبل', 'المرة القادمة', 'لاحقاً', 'لاحقا', 'قريباً', 'قريبا']
        }

        # Punctuation patterns indicating urgency
        self.urgent_punctuation = ['!!!', '!', '؟؟', '??']

    # -------- Keyword/Punctuation Helpers -------- #
    def contains_urgent_keywords(self, text: str) -> bool:
        text_lower = text.lower()
        return any(keyword in text_lower for kws in self.urgent_keywords.values() for keyword in kws)

    def contains_non_urgent_keywords(self, text: str) -> bool:
        text_lower = text.lower()
        return any(keyword in text_lower for kws in self.non_urgent_keywords.values() for keyword in kws)

    def has_urgent_punctuation(self, text: str) -> bool:
        return any(pattern in text for pattern in self.urgent_punctuation)

    def count_exclamations(self, text: str) -> int:
        return text.count('!') + text.count('؟')

    def get_text_length_category(self, text: str) -> str:
        length = len(text.split())
        if length <= 5:
            return "short"
        elif length <= 15:
            return "medium"
        else:
            return "long"

    # -------- Labeling Functions (for Snorkel) -------- #
    def create_labeling_functions(self) -> List[LabelingFunction]:
        if not SNORKEL_AVAILABLE:
            raise ImportError("Snorkel is not installed. Install snorkel to use labeling functions.")

        @labeling_function()
        def lf_urgent_keywords(x):
            return self.URGENT if self.contains_urgent_keywords(x.text) else self.ABSTAIN

        @labeling_function()
        def lf_non_urgent_keywords(x):
            return self.NON_URGENT if self.contains_non_urgent_keywords(x.text) else self.ABSTAIN

        @labeling_function()
        def lf_urgent_punctuation(x):
            return self.URGENT if self.has_urgent_punctuation(x.text) else self.ABSTAIN

        @labeling_function()
        def lf_urgency_by_length_and_emotion(x):
            exclamations = self.count_exclamations(x.text)
            length_cat = self.get_text_length_category(x.text)
            if exclamations >= 2 and length_cat == "short":
                return self.URGENT
            elif exclamations == 0 and length_cat == "long":
                return self.NON_URGENT
            return self.ABSTAIN

        @labeling_function()
        def lf_demand_words(x):
            demand_patterns = ['يجب أن', 'لازم', 'ضروري أن', 'مطلوب منكم']
            return self.URGENT if any(p in x.text.lower() for p in demand_patterns) else self.ABSTAIN

        @labeling_function()
        def lf_service_issues(x):
            critical_issues = ['لا يعمل', 'معطل', 'خراب', 'تعطل', 'عطل']
            minor_issues = ['بسيط', 'مش مهم', 'عادي']
            text_lower = x.text.lower()
            if any(issue in text_lower for issue in critical_issues):
                return self.URGENT
            elif any(issue in text_lower for issue in minor_issues):
                return self.NON_URGENT
            return self.ABSTAIN

        @labeling_function()
        def lf_time_sensitivity(x):
            urgent_time = ['فوراً', 'حالاً', 'الآن', 'بسرعة', 'عاجل']
            non_urgent_time = ['لاحقاً', 'في المستقبل', 'المرة القادمة']
            text_lower = x.text.lower()
            if any(word in text_lower for word in urgent_time):
                return self.URGENT
            elif any(word in text_lower for word in non_urgent_time):
                return self.NON_URGENT
            return self.ABSTAIN

        return [
            lf_urgent_keywords,
            lf_non_urgent_keywords,
            lf_urgent_punctuation,
            lf_urgency_by_length_and_emotion,
            lf_demand_words,
            lf_service_issues,
            lf_time_sensitivity,
        ]
