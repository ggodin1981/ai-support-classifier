from fastapi.testclient import TestClient
from app.main import app

client = TestClient(app)

def test_health():
    response = client.get("/health")
    assert response.status_code == 200
    assert response.json()["status"] == "healthy"

def test_predict_requires_api_key():
    response = client.post("/predict", json={"text": "I want a refund"})
    assert response.status_code == 401

def test_predict_success():
    response = client.post(
        "/predict",
        headers={"x-api-key": "dev-secret-key"},
        json={"text": "I want a refund"},
    )
    assert response.status_code == 200
    data = response.json()
    assert "category" in data
    assert "confidence" in data
