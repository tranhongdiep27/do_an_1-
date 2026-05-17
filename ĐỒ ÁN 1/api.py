from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
import joblib
import numpy as np

app = FastAPI()

model = joblib.load("car_model.pkl")
scaler = joblib.load("scaler.pkl")


class CarInput(BaseModel):
    age: float
    salary: float
    net_worth: float


@app.post("/predict")
def predict(data: CarInput):
    try:
        X = np.array([[
            data.age,
            data.salary,
            data.net_worth
        ]])

        X_scaled = scaler.transform(X)

        prediction = model.predict(X_scaled)

        return {
            "predicted_car_purchase_amount": float(prediction[0])
        }

    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=str(e)
        )