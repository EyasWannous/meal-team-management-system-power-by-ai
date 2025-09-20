from fastapi import APIRouter, HTTPException
from pydantic import BaseModel, Field
from typing import List, Optional, Union
from FeedbackAnalysis.prediction import models, predict_sentiment_two_stage
from FeedbackAnalysis.snorkel_model import predict_urgency


# Pydantic models for request and response validation
class SentimentRequest(BaseModel):
    text: Union[str, List[str]]

class PredictionResult(BaseModel):
    text: str
    prediction: str
    
class TextList(BaseModel):
    texts: List[str]

feadback_router = APIRouter(tags=["Sentiment Analysis"])

@feadback_router.post("/predict", response_model=List[PredictionResult])
def predict(request: SentimentRequest):
    """
    Predicts sentiment for a single text string or a list of strings.
    """
    if not models:
        raise HTTPException(
            status_code=503,
            detail="Models are not loaded. The service is unavailable."
        )

    text_to_process = [request.text] if isinstance(request.text, str) else request.text

    if not text_to_process:
        raise HTTPException(status_code=400, detail="Input text cannot be empty.")

    predictions = predict_sentiment_two_stage(text_to_process)
    return predictions

@feadback_router.post("/predict/urgency")
def predict_urgency_endpoint(request: SentimentRequest):
    """
    Endpoint to classify negative feedback into 'urgent' or 'non-urgent'.
    """
    if not request.text:
        raise HTTPException(status_code=400, detail="Input text list cannot be empty.")
    
    # Call the new prediction function
    text_to_process = [request.text] if isinstance(request.text, str) else request.text

    predictions = predict_urgency(text_to_process)
    
    # Check if the model failed to load
    if predictions and 'error' in predictions[0]:
        raise HTTPException(status_code=503, detail=predictions[0]['error'])
        
    return {"predictions": predictions}