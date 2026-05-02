from functools import lru_cache
from typing import Tuple
import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from .dataset import TRAINING_DATA

MODEL_VERSION = "v1.0.0-demo"

class SupportClassifier:
    def __init__(self):
        texts = [item[0] for item in TRAINING_DATA]
        labels = [item[1] for item in TRAINING_DATA]
        self.vectorizer = TfidfVectorizer(ngram_range=(1, 2))
        features = self.vectorizer.fit_transform(texts)
        self.model = LogisticRegression(max_iter=1000)
        self.model.fit(features, labels)

    def predict(self, text: str) -> Tuple[str, float]:
        features = self.vectorizer.transform([text])
        category = self.model.predict(features)[0]
        confidence = float(np.max(self.model.predict_proba(features)))
        return category, round(confidence, 4)

@lru_cache
def get_classifier() -> SupportClassifier:
    return SupportClassifier()
