import io
import traceback
from pathlib import Path
from fastapi import FastAPI, File, UploadFile, HTTPException
import keras
import tensorflow as tf
import requests
import numpy as np
from PIL import Image
from typing import Optional, Dict, Any


print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
folder = Path("./saved_models/keras")
for item in folder.iterdir():
    print(item.name)
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")
print("*****************************************")

try:
    from u_infer import predict_tumor_risk

    SYMPTOM_PREDICTION_ENABLED = True
    print("Symptom prediction function loaded successfully.")
except ImportError:
    print(
        "Warning: Could not import 'predict_tumor_risk'. Symptom prediction endpoint will be disabled."
    )
    SYMPTOM_PREDICTION_ENABLED = False

    def predict_tumor_risk(symptoms: dict):
        raise NotImplementedError("Symptom prediction module not found.")


MODEL1_PATH = Path("./saved_models/keras/brain_tumor_model.keras")
MODEL2_PATH = Path("./saved_models/keras/tumor_classes_imp.keras")

IMG_HEIGHT, IMG_WIDTH = 256, 256

app = FastAPI(title="Brain Tumor Prediction API")

# --- Load Models ---
model_image_presence = None
model_image_class = None

try:
    print("Loading Image Presence Model (.keras)...")
    if MODEL1_PATH.exists():
        model_image_presence = keras.models.load_model(MODEL1_PATH)
        model_image_presence.summary()
        print(f"Image Presence model loaded from: {MODEL1_PATH}")
    else:
        print(f"Warning: Image presence model not found at {MODEL1_PATH}")

    print("Loading Image Classification Model (.keras)...")
    if MODEL2_PATH.exists():
        model_image_class = keras.models.load_model(MODEL2_PATH)
        model_image_class.summary()
        print(f"Image Classification model loaded from: {MODEL2_PATH}")
    else:
        print(f"Warning: Image class model not found at {MODEL2_PATH}")

except Exception as e:
    print(f"CRITICAL ERROR loading Keras models: {e}")
    print(traceback.format_exc())

class_names_model1 = ["No Tumor", "Tumor"]
class_names_model2 = ["glioma", "meningioma", "pituitary"]


# --- Helper Functions ---
def read_imagefile(file_bytes: bytes) -> np.ndarray:
    """Read, resize, and preprocess image for Keras model input."""
    try:
        image = Image.open(io.BytesIO(file_bytes)).convert("RGB")
        image = image.resize((IMG_WIDTH, IMG_HEIGHT))
        img_array = np.array(image).astype("float32")
        # img_array = img_array / 255.0
        img_array = np.expand_dims(img_array, axis=0)
        return img_array
    except Exception as e:
        print(f"Error reading/processing image file: {e}")
        raise ValueError("Invalid image file or format.") from e


# --- API Endpoints ---
@app.get("/")
async def root():
    return {"message": "Brain Tumor Prediction API is running!"}


@app.get("/predict/image", tags=["Image Prediction"])
async def predict_image_combined(image_url: str):
    """
    Predicts tumor presence and class (if present) from an MRI image URL using .keras models.
    """
    if model_image_presence is None:
        raise HTTPException(
            status_code=503, detail="Image presence prediction model not available."
        )

    try:
        # Download the image from URL
        response = requests.get(image_url)
        if response.status_code != 200:
            raise HTTPException(
                status_code=400, detail=f"Failed to fetch image from URL: {response.status_code}"
            )
        
        contents = response.content
        image_array = read_imagefile(contents)

        # --- Presence Prediction ---
        print("Predicting tumor presence...")
        preds1_raw = model_image_presence.predict(image_array, verbose=0)
        # Apply softmax to get probabilities summing to 1
        preds1_softmax = tf.nn.softmax(preds1_raw[0]).numpy()
        predicted_index1 = int(np.argmax(preds1_softmax))
        predicted_class1 = class_names_model1[predicted_index1]
        confidence1 = float(np.max(preds1_softmax))
        print(
            f"Presence Raw Preds: {preds1_raw}, Softmax: {preds1_softmax}, Prediction: {predicted_class1}, Conf: {confidence1:.4f}"
        )

        result = {
            "presence_prediction": {
                "prediction": predicted_class1,
                "confidence": confidence1,
            }
        }

        if predicted_class1.lower() == "tumor":
            if model_image_class is None:
                print("Warning: Tumor detected, but class prediction model not loaded.")
                result["class_prediction"] = {
                    "prediction": "N/A",
                    "confidence": 0.0,
                    "detail": "Class model not available.",
                }
            else:
                print("Predicting tumor class...")
                preds2_raw = model_image_class.predict(image_array, verbose=0)
                preds2_softmax = tf.nn.softmax(preds2_raw[0]).numpy()
                predicted_index2 = int(np.argmax(preds2_softmax))
                predicted_class2 = class_names_model2[predicted_index2]
                confidence2 = float(np.max(preds2_softmax))
                print(
                    f"Class Raw Preds: {preds2_raw}, Softmax: {preds2_softmax}, Prediction: {predicted_class2}, Conf: {confidence2:.4f}"
                )
                result["class_prediction"] = {
                    "prediction": predicted_class2,
                    "confidence": confidence2,
                }

        return result
    except requests.RequestException as re:
        raise HTTPException(status_code=400, detail=f"Error fetching image: {str(re)}")
    except ValueError as ve:  # Catch image processing errors
        raise HTTPException(status_code=400, detail=str(ve))
    except Exception as e:
        print(f"Error during image prediction: {e}")
        print(traceback.format_exc())
        raise HTTPException(
            status_code=500, detail=f"Error during image prediction: {str(e)}"
        )


@app.post("/predict/symptoms", tags=["Symptom Prediction"])
async def predict_symptoms(symptoms: dict):
    """
    Predicts brain tumor risk based on patient symptoms using the external function.
    Input is a raw dictionary.
    """
    if not SYMPTOM_PREDICTION_ENABLED:
        raise HTTPException(
            status_code=503, detail="Symptom prediction functionality is not available."
        )
    try:
        result = predict_tumor_risk(symptoms)

        if "error" in result:
            status_code = (
                400 if "validation" in result.get("message", "").lower() else 500
            )
            raise HTTPException(
                status_code=status_code,
                detail=f"Symptom prediction failed: {result['error']} - {result.get('message', '')}",
            )

        response = {
            "probability": result.get("probability"),
            "risk": result.get("risk"),
        }
        response = {k: v for k, v in response.items() if v is not None}

        return response
    except ValueError as ve:
        raise HTTPException(
            status_code=422, detail=f"Input validation error: {str(ve)}"
        )
    except NotImplementedError as nie:
        raise HTTPException(status_code=501, detail=str(nie))
    except Exception as e:
        print(f"Error during symptom prediction endpoint: {e}")
        print(traceback.format_exc())
        raise HTTPException(
            status_code=500, detail=f"Error during symptom prediction: {str(e)}"
        )


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000, log_level="info")

