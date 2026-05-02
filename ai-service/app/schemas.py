from pydantic import BaseModel, Field

class PredictionRequest(BaseModel):
    text: str = Field(..., min_length=2, max_length=5000, examples=["I want a refund"])

class PredictionResponse(BaseModel):
    category: str
    confidence: float
    model_version: str
