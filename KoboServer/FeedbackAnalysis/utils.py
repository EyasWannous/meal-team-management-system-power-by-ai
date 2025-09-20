import os
import re
import string
from typing import List, Union
from fastapi import HTTPException
import joblib
import nltk
from nltk.corpus import stopwords
from nltk.tokenize import word_tokenize
from pydantic import BaseModel
from camel_tools.tokenizers.word import simple_word_tokenize

# ==============================================================================
# 1. SETUP AND PRELIMINARIES
# ==============================================================================

# Ensure NLTK data is downloaded (only needs to be done once)
# NEW AND CORRECTED CODE
# try:
#     stopwords.words('arabic')
#     nltk.data.find('tokenizers/punkt')
#     nltk.data.find('tokenizers/punkt_tab') # This just checks if it exists
# except LookupError:
#     print("Downloading required NLTK data...")
#     nltk.download('stopwords', quiet=True)
#     nltk.download('punkt', quiet=True)
#     nltk.download('punkt_tab', quiet=True) # This downloads if it's missing
#     print("NLTK data download complete.")

try:
    stopwords.words('arabic')
except LookupError:
    print("Downloading required NLTK data (stopwords)...")
    nltk.download('stopwords', quiet=True)
    print("NLTK data download complete.")

# ==============================================================================
# 2. TEXT PREPROCESSING LOGIC (Copied from your script)
# ==============================================================================

arabic_punctuations = '''`÷×؛<>_()&^%][ـ،/:".,'{}~¦+|”…“–ـ'''
english_punctuations = string.punctuation
punctuations_list = arabic_punctuations + english_punctuations
stop_words = list(set(stopwords.words('arabic')))

# Remove specific negative stop words as they are important for sentiment
negative_stop_words_to_keep = ['لا', 'لكن', 'ولكن', 'ليس', 'لم', 'لن', 'غير', 'ما']
for word in negative_stop_words_to_keep:
    if word in stop_words:
        stop_words.remove(word)

emoji_map = {
    '😀': 'سعيد', '😁': 'ابتسامة عريضة', '😂': 'ضحك', '🤣': 'ضحك شديد', '😃': 'فرح',
    '😄': 'سعادة', '😅': 'ضحك مع عرق', '😆': 'قهقهة', '😉': 'غمزة', '😊': 'ابتسامة خجولة',
    '😍': 'حب واعجاب', '😘': 'قبلة', '😗': 'قبلة خفيفة', '😙': 'قبلة بابتسامة', '😚': 'قبلة بخجل',
    '😋': 'طعام لذيذ', '😎': 'فخور', '🤩': 'منبهر', '🥳': 'احتفال', '😒': 'غير راض',
    '😞': 'خيبة أمل', '😔': 'حزين', '😢': 'بكاء', '😭': 'بكاء شديد', '😩': 'تعب',
    '😫': 'إرهاق', '😤': 'غضب', '😡': 'غاضب', '🤬': 'غضب شديد', '😱': 'خوف',
    '😨': 'مرعوب', '😰': 'قلق', '😳': 'إحراج', '🥺': 'رجاء / استعطاف', '😐': 'محايد',
    '😶': 'بدون كلام', '🙄': 'تدحرج عيون', '🤔': 'تفكير', '🤨': 'شك', '😴': 'نائم',
    '🤤': 'يسيل لعابه', '😷': 'مريض', '🤒': 'مريض بالحمى', '🤕': 'مصاب', '🤢': 'غثيان',
    '🤮': 'تقيؤ', '🥶': 'بارد جدا', '🥵': 'حار جدا', '👍': 'موافق', '👎': 'غير_موافق',
    '👌': 'تمام', '✌️': 'سلام', '🤞': 'أمل', '🤟': 'أحبك', '🙏': 'دعاء / رجاء',
    '👏': 'تصفيق', '🙌': 'فرح كبير', '🖐️': 'يد مرفوعة', '✋': 'قف', '👋': 'تحية',
    '❤️': 'حب', '💔': 'قلب مكسور', '💕': 'حب مزدوج', '💖': 'حب متألق', '💗': 'قلب نابض',
    '💓': 'قلب يخفق', '💞': 'حب متبادل', '💘': 'سهم الحب', '🎉': 'احتفال', '✨': 'تألق',
    '⭐': 'نجمة', '🌟': 'نجمة متألقة', '🔥': 'نار / شيء رائع', '💯': 'ممتاز', '✅': 'صح',
    '❌': 'خطأ', '⚠️': 'تحذير', '❗': 'تعجب', '❓': 'سؤال', '🚫': 'ممنوع', '⛔': 'حظر',
}

def remove_harakat(text):
    return re.sub(r'[\u064B-\u0652\u0670]', '', text)

def convert_hamzat(text):
    return re.sub(r'\b[إأ]', 'ا', text)

def convert_taa(text):
    return re.sub(r'(\b\w+)ه\b', r'\1ة', text)

def convert_alif_maksoura(text):
    return re.sub(r'ى\b', 'ا', text)

def remove_symbol_puncution(text):
    return re.sub(r'[^\w\s]', '', text)

def remove_english_chars(text):
    return re.sub(r'[a-zA-Z]', '', text)

def remove_links(text):
    return re.sub(r'http\S+|www\.\S+', '', text)

def remove_mentions(text):
    return re.sub(r'@\w+', '', text)

def remove_Hashtag(text):
    return re.sub(r'#\w+', '', text)

def remove_spaces(text):
    return re.sub(r'\s+', ' ', text).strip()

def remove_tatweel(text):
    return re.sub(r'ـ+', '', text)

def normalize_digits(text):
    arabic_indic_to_western = str.maketrans("٠١٢٣٤٥٦٧٨٩", "0123456789")
    eastern_arabic_indic_to_western = str.maketrans("۰۱۲۳۴۵۶۷۸۹", "0123456789")
    text = text.translate(arabic_indic_to_western)
    return text.translate(eastern_arabic_indic_to_western)

def remove_repeated_chars(text):
    return re.sub(r'(.)\1{2,}', r'\1', text)

def remove_al_taareef(text):
    return re.sub(r'\bال([^\s]+)', r'\1', text)

def remove_stop_word(text):
    # OLD LINE (DELETE THIS)
    # tokens = word_tokenize(text, language='arabic')

    # NEW AND CORRECTED LINE
    tokens = simple_word_tokenize(text)

    tokens = [t for t in tokens if t not in stop_words]
    return ' '.join(tokens)

def replace_emojis(text):
    for emoji, replacement in emoji_map.items():
        text = text.replace(emoji, f' {replacement} ')
    return text

def apply_text_operations(operations, text):
    for operation_name in operations:
        operation = globals().get(operation_name)
        if callable(operation):
            text = operation(text)
        else:
            print(f"Warning: Operation '{operation_name}' not found.")
    return text

operations_order = [
    "remove_links", "remove_mentions", "remove_Hashtag", "replace_emojis",
    "remove_tatweel", "remove_harakat", "convert_hamzat", "convert_taa",
    "convert_alif_maksoura", "remove_al_taareef", "normalize_digits",
    "remove_symbol_puncution", "remove_english_chars", "remove_repeated_chars",
    "remove_spaces", "remove_stop_word"
]
