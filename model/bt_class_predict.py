import numpy as np
import keras
import tensorflow as tf
from PIL import Image
import os

def predict_bt_class(image_path, model_path="./saved_models/keras/tumor_classes_imp.keras", img_height=256, img_width=256):
    """
    Predict the brain tumor class for a given image file.

    Args:
        image_path (str): Path to the image file.
        model_path (str): Path to the saved keras model.
        img_height (int): Image height for resizing.
        img_width (int): Image width for resizing.

    Returns:
        dict: {
            "predicted_class": str,
            "probabilities": np.ndarray,
            "class_names": list
        }
    """
    # Resolve model path to absolute path
    model_path = os.path.abspath(model_path)
    print(f"Resolved model path: {model_path}")  # Debug print
    # Check if model file exists
    if not os.path.isfile(model_path):
        raise FileNotFoundError(f"Model file not found at '{model_path}'. Please check the path.")
    # Load model
    model = keras.models.load_model(model_path)
    # Define your class names here in the same order as used during training
    class_names = ['glioma', 'meningioma', 'pituitary']  # <-- update as needed
    # Load and preprocess image
    img = Image.open(image_path).convert("RGB")
    img = img.resize((img_width, img_height))
    img_array= np.array(img).astype("float32")
    # img_array = np.array(img) / 255.0
    img_array = np.expand_dims(img_array, axis=0)  # Add batch dimension

    # Predict
    preds = model.predict(img_array)
    preds_softmax = tf.nn.softmax(preds[0]).numpy()
    pred_idx = np.argmax(preds_softmax)
    predicted_class = class_names[pred_idx]

    return {
        "predicted_class": predicted_class,
        "probabilities": preds_softmax,  # Return softmax probabilities
        "class_names": class_names
    }
# Example usage:
if __name__ == "__main__":
    result = predict_bt_class("/home/mohsen/src/projects/bt/training/data/BT_classes/Testing/glioma/Te-gl_0019.jpg")
    print("Predicted class:", result["predicted_class"])
    print("Probabilities:", result["probabilities"])
    print("Class names:", result["class_names"])
    percent_probs = [f"{p*100:.2f}%" for p in result["probabilities"]]
    print("Probabilities (%):", percent_probs)
    print("--------------------------------------------------")
    result = predict_bt_class("/home/mohsen/src/projects/bt/training/data/BT_classes/Testing/meningioma/Te-me_0019.jpg")
    print("Predicted class:", result["predicted_class"])
    print("Probabilities:", result["probabilities"])
    print("Class names:", result["class_names"])
    percent_probs = [f"{p*100:.2f}%" for p in result["probabilities"]]
    print("Probabilities (%):", percent_probs)
    print("--------------------------------------------------")
    result = predict_bt_class("/home/mohsen/src/projects/bt/training/data/BT_classes/Testing/pituitary/Te-pi_0024.jpg")
    print("Predicted class:", result["predicted_class"])
    print("Probabilities:", result["probabilities"])
    print("Class names:", result["class_names"])
    percent_probs = [f"{p*100:.2f}%" for p in result["probabilities"]]
    print("Probabilities (%):", percent_probs)
