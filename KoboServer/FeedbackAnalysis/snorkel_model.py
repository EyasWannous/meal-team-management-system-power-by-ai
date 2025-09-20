import os
import joblib
import pandas as pd
from snorkel.labeling import PandasLFApplier
from snorkel.utils import probs_to_preds
from snorkel.labeling.model import LabelModel

from .utils import apply_text_operations, operations_order
from .arabic_urgency_classifier import ArabicUrgencyClassifier  # put your class in arabic_urgency_classifier.py

models = {}
classifier = None
applier = None


def load_urgency_model():
    """Load the trained Snorkel LabelModel for urgency detection."""
    global models, classifier, applier
    print("Loading Snorkel LabelModel for Arabic urgency classification...")

    base_load_path = "FeedbackAnalysis/snorkel"  # adjust this to your real path
    model_path = os.path.join(base_load_path, "saved_label_model.pkl")

    try:
        # Load the label model
        label_model = LabelModel(cardinality=2)
        label_model.load(model_path)

        # Recreate the same labeling functions used in training
        classifier = ArabicUrgencyClassifier()
        lfs = classifier.create_labeling_functions()
        applier = PandasLFApplier(lfs=lfs)

        models["snorkel_label_model"] = label_model
        print("Snorkel LabelModel loaded successfully.")

    except FileNotFoundError as e:
        print(f"Error loading Snorkel model file: {e}")
        models.clear()


def predict_urgency(text_list: list):
    """Predict urgency for a list of Arabic feedback texts using the Snorkel LabelModel."""
    if not models or "snorkel_label_model" not in models:
        raise RuntimeError("Snorkel model not loaded. Call load_models() first.")

    if not text_list:
        return []

    # Preprocess input texts
    df_inference = pd.DataFrame(text_list, columns=["original_text"])
    df_inference["text"] = df_inference["original_text"].apply(
        lambda text: apply_text_operations(operations_order, str(text))
    )

    # Apply labeling functions
    L_inference = applier.apply(df=df_inference)

    # Predict with the label model
    label_model = models["snorkel_label_model"]
    probs = label_model.predict_proba(L=L_inference)
    preds = probs_to_preds(probs)

    # Map numeric predictions to labels
    label_map = {0: "Not Urgent", 1: "Urgent"}
    df_inference["predicted_label"] = [label_map[p] for p in preds]
    df_inference["confidence"] = probs.max(axis=1)

    return df_inference.to_dict(orient="records")
