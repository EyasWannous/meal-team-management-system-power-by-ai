import os
import joblib
from .utils import apply_text_operations, operations_order

models = {}

def load_models():
    """Load all machine learning models and vectorizers when the app starts."""
    print("Loading machine learning models and vectorizers...")
    base_load_path = 'FeedbackAnalysis'
    try:
        models['vectorizer_s1'] = joblib.load(os.path.join(base_load_path, 'joblib', 'tfidf', 'tfidfs1_vectorizer.joblib'))
        models['model_s1'] = joblib.load(os.path.join(base_load_path, 'joblib', 'model', 'svm_grid_s1.joblib'))
        models['vectorizer_s2'] = joblib.load(os.path.join(base_load_path, 'joblib', 'tfidf', 'tfidfs2_vectorizer.joblib'))
        models['model_s2'] = joblib.load(os.path.join(base_load_path, 'joblib', 'model', 'svm_grid_s2.joblib'))
        print("Models and vectorizers loaded successfully.")
    except FileNotFoundError as e:
        print(f"Error loading model files: {e}")
        print("Please ensure the 'FeedbackAnalysis' directory is structured correctly and all model files are present.")
        models.clear() # Clear any partially loaded models

def predict_sentiment_two_stage(text_list: list):
    """Predicts sentiment using the two-stage pipeline."""
    results = []
    vectorizer1 = models['vectorizer_s1']
    model1 = models['model_s1']
    vectorizer2 = models['vectorizer_s2']
    model2 = models['model_s2']

    for t in text_list:
        clean_text = apply_text_operations(operations_order, str(t))

        # Stage 1: Positive vs. Non-Positive
        text_vec_s1 = vectorizer1.transform([clean_text])
        stage1_pred = model1.predict(text_vec_s1)[0]

        if stage1_pred == 0:
            prediction = 'Positive'
        else:
            # Stage 2: Negative vs. Neutral
            text_vec_s2 = vectorizer2.transform([clean_text])
            stage2_pred = model2.predict(text_vec_s2)[0]
            prediction = 'Neutral' if stage2_pred == 1 else 'Negative'

        results.append({'text': t, 'prediction': prediction})
    return results