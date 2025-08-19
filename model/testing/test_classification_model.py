import os
import sys
import time
import datetime
import numpy as np
from pathlib import Path
import tensorflow as tf
from keras.models import load_model
from PIL import Image
import pandas as pd
import matplotlib.pyplot as plt
import json

# Path to the model
MODEL_PATH = Path("./saved_models/keras/tumor_classes_imp.keras")

# Paths to test image folders - add your test folder paths here
# Each folder should be named after the class it contains
TEST_FOLDERS = [
    Path("./testing/data/glioma"),
    Path("./testing/data/meningioma"),
    Path("./testing/data/pituitary"),
]

# Path to save results
RESULTS_DIR = Path("./testing/results")

# Image dimensions (match the model's expected input)
IMG_HEIGHT, IMG_WIDTH = 256, 256

# ========== CONFIGURATION ==========
# Class names for model prediction
class_names = ["glioma", "meningioma", "pituitary"]

def ensure_dirs():
    """Ensure results directory exists"""
    RESULTS_DIR.mkdir(parents=True, exist_ok=True)

def load_keras_model(model_path):
    """Load and return the Keras model"""
    print(f"Loading model from {model_path}...")
    try:
        model = load_model(model_path)
        model.summary()
        return model
    except Exception as e:
        print(f"Error loading model: {e}")
        sys.exit(1)

def process_image(image_path):
    """Load, preprocess and return an image for model prediction"""
    try:
        img = Image.open(image_path).convert("RGB")
        img = img.resize((IMG_WIDTH, IMG_HEIGHT))
        img_array = np.array(img).astype("float32")
        # img_array = img_array / 255.0  # Uncomment if normalization is needed
        img_array = np.expand_dims(img_array, axis=0)
        return img_array
    except Exception as e:
        print(f"Error processing image {image_path}: {e}")
        return None

def predict_image(model, image_array):
    """Make prediction using the model"""
    preds_raw = model.predict(image_array, verbose=0)
    preds_softmax = tf.nn.softmax(preds_raw[0]).numpy()
    predicted_index = int(np.argmax(preds_softmax))
    predicted_class = class_names[predicted_index]
    confidence = float(np.max(preds_softmax))
    
    return {
        "raw_prediction": preds_raw[0].tolist(),
        "probabilities": preds_softmax.tolist(),
        "predicted_class": predicted_class,
        "predicted_index": predicted_index,
        "confidence": confidence
    }

def evaluate_model(model, test_folders):
    """Evaluate model performance on test folders"""
    results = {
        "overall": {"total": 0, "correct": 0, "accuracy": 0},
        "by_class": {},
        "predictions": []
    }
    
    for folder in test_folders:
        if not folder.exists():
            print(f"Warning: Folder {folder} does not exist. Skipping...")
            continue
            
        true_class = folder.name.lower()
        if true_class not in results["by_class"]:
            results["by_class"][true_class] = {
                "total": 0, "correct": 0, "accuracy": 0
            }
            
        print(f"Processing {true_class} images from {folder}...")
        
        image_files = list(folder.glob("*.jpg")) + list(folder.glob("*.png")) + list(folder.glob("*.jpeg"))
        
        for img_path in image_files:
            results["overall"]["total"] += 1
            results["by_class"][true_class]["total"] += 1
            
            img_array = process_image(img_path)
            if img_array is None:
                continue
                
            prediction = predict_image(model, img_array)
            prediction["image_path"] = str(img_path)
            prediction["true_class"] = true_class
            
            is_correct = prediction["predicted_class"].lower() == true_class.lower()
            
            if is_correct:
                results["overall"]["correct"] += 1
                results["by_class"][true_class]["correct"] += 1
                
            prediction["is_correct"] = is_correct
            results["predictions"].append(prediction)
            
            # Print progress
            if results["overall"]["total"] % 10 == 0:
                print(f"Processed {results['overall']['total']} images...")
    
    # Calculate accuracy metrics
    if results["overall"]["total"] > 0:
        results["overall"]["accuracy"] = results["overall"]["correct"] / results["overall"]["total"]
        
    for class_name, stats in results["by_class"].items():
        if stats["total"] > 0:
            stats["accuracy"] = stats["correct"] / stats["total"]
    
    return results

def save_results(results, model_name="classification"):
    """Save evaluation results to file"""
    timestamp = datetime.datetime.now().strftime("%Y%m%d_%H%M%S")
    results_file = RESULTS_DIR / f"{model_name}_results_{timestamp}.json"
    summary_file = RESULTS_DIR / f"{model_name}_summary_{timestamp}.txt"
    
    # Save detailed results as JSON
    with open(results_file, 'w') as f:
        json.dump(results, f, indent=2)
    
    # Save summary as text
    with open(summary_file, 'w') as f:
        f.write(f"== Brain Tumor Classification Model Evaluation Results ==\n")
        f.write(f"Model: {MODEL_PATH}\n")
        f.write(f"Date: {datetime.datetime.now().strftime('%Y-%m-%d %H:%M:%S')}\n\n")
        f.write(f"Overall Accuracy: {results['overall']['accuracy']:.4f} ({results['overall']['correct']}/{results['overall']['total']})\n\n")
        
        f.write("Results by Class:\n")
        for class_name, stats in results["by_class"].items():
            f.write(f"- {class_name}: {stats['accuracy']:.4f} ({stats['correct']}/{stats['total']})\n")
    
    print(f"Results saved to {results_file} and {summary_file}")
    return results_file, summary_file

def plot_confusion_matrix(results):
    """Plot confusion matrix of results"""
    # Extract predictions for confusion matrix
    y_true = []
    y_pred = []
    
    class_to_index = {class_name.lower(): i for i, class_name in enumerate(class_names)}
    
    for pred in results["predictions"]:
        true_label = class_to_index.get(pred["true_class"].lower(), 0)
        pred_label = pred["predicted_index"]
        
        y_true.append(true_label)
        y_pred.append(pred_label)
    
    # Calculate confusion matrix
    from sklearn.metrics import confusion_matrix, ConfusionMatrixDisplay
    
    cm = confusion_matrix(y_true, y_pred)
    
    # Plot
    timestamp = datetime.datetime.now().strftime("%Y%m%d_%H%M%S")
    plot_file = RESULTS_DIR / f"classification_confusion_matrix_{timestamp}.png"
    
    fig, ax = plt.subplots(figsize=(10, 8))
    disp = ConfusionMatrixDisplay(confusion_matrix=cm, display_labels=class_names)
    disp.plot(ax=ax, cmap=plt.cm.Blues, values_format="d")
    plt.title("Brain Tumor Classification Model - Confusion Matrix")
    plt.savefig(plot_file)
    print(f"Confusion matrix saved to {plot_file}")

def print_summary(results):
    """Print a summary of the results to console"""
    print("\n" + "=" * 50)
    print("BRAIN TUMOR CLASSIFICATION MODEL EVALUATION RESULTS")
    print("=" * 50)
    
    print(f"\nOverall Accuracy: {results['overall']['accuracy']:.4f} ({results['overall']['correct']}/{results['overall']['total']})")
    
    print("\nResults by Class:")
    for class_name, stats in results["by_class"].items():
        print(f"- {class_name}: {stats['accuracy']:.4f} ({stats['correct']}/{stats['total']})")
    
    print("=" * 50)

def main():
    """Main function"""
    print("Starting brain tumor classification model evaluation...")
    
    ensure_dirs()
    
    # Load model
    model = load_keras_model(MODEL_PATH)
    
    # Run evaluation
    start_time = time.time()
    results = evaluate_model(model, TEST_FOLDERS)
    end_time = time.time()
    
    # Print timing
    print(f"\nEvaluation completed in {end_time - start_time:.2f} seconds")
    
    # Save and display results
    save_results(results, model_name="classification")
    print_summary(results)
    
    # Create confusion matrix
    try:
        plot_confusion_matrix(results)
    except Exception as e:
        print(f"Could not generate confusion matrix: {e}")

if __name__ == "__main__":
    main()
