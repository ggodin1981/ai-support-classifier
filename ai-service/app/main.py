import os
import logging
from fastapi import FastAPI, Header, HTTPException, status
from .model import MODEL_VERSION, get_classifier
from .schemas import PredictionRequest, PredictionResponse

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger("ai-support-classifier")

API_KEY = os.getenv("AI_SERVICE_API_KEY", "dev-secret-key")

app = FastAPI(
    title="AI Support Classifier Service",
    description="NLP microservice for classifying customer support messages.",
    version=MODEL_VERSION,
)

def validate_api_key(x_api_key: str | None):
    if x_api_key != API_KEY:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Invalid or missing API key",
        )

@app.get("/health")
def health():
    return {"status": "healthy", "model_version": MODEL_VERSION}

@app.post("/predict", response_model=PredictionResponse)
def predict(request: PredictionRequest, x_api_key: str | None = Header(default=None)):
    validate_api_key(x_api_key)
    classifier = get_classifier()
    category, confidence = classifier.predict(request.text)
    logger.info("Prediction completed category=%s confidence=%s", category, confidence)
    return PredictionResponse(
        category=category,
        confidence=confidence,
        model_version=MODEL_VERSION,
    )
