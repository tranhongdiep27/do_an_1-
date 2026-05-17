from fastapi import FastAPI
import joblib
import numpy as np

app = FastAPI()

model = joblib.load("model.pkl")
scaler = joblib.load("scaler.pkl")

@app.post("/predict")
def predict(data: dict):
    try:
        age = float(data["age"])
        salary = float(data["salary"])
        net_worth = float(data["net_worth"])

        X = np.array([[age, salary, net_worth]])

        # chuẩn hóa dữ liệu
        X = scaler.transform(X)

        # dự đoán
        result = model.predict(X)

        return {
            "prediction": float(result[0])
        }

    except Exception as e:
        return {
            "error": str(e)
        }