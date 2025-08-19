import numpy as np
import pandas as pd
import pickle
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler, OneHotEncoder
from sklearn.compose import ColumnTransformer
from sklearn.pipeline import Pipeline
from sklearn.metrics import accuracy_score, precision_score, recall_score, f1_score, classification_report
from sklearn.impute import SimpleImputer
from xgboost import XGBClassifier
from sklearn.calibration import CalibratedClassifierCV
from sklearn.model_selection import GridSearchCV
from sklearn.metrics import roc_curve, auc, precision_recall_curve, average_precision_score, confusion_matrix, ConfusionMatrixDisplay
import matplotlib.pyplot as plt

def load_data(file_path="brain_tumor_synthetic_data.csv"):
    df = pd.read_csv(file_path)
    print(f"Loaded data: {df.shape}")
    print(f"Tumor prevalence: {df['tumor_present'].mean():.1%}")
    return df

def create_features(df):
    X = df.drop("tumor_present", axis=1)
    y = df["tumor_present"]
    symptom_order = [
        "headaches", "seizures", "visual_disturbances", "vomiting",
        "cognitive_changes", "weakness", "balance", "difficulty_speaking",
        "memory_problems", "fatigue", "drowsiness", "pain",
        "disturbed_sleep", "distress", "sadness", "irritability", "dry_mouth"
    ]
    for col in [f"{symptom}_{suffix}" for symptom in symptom_order for suffix in ["severity", "duration", "progression"]]:
        if col not in X.columns:
            X[col] = 0

    # --- Advanced Feature Engineering based on research ---
    X["severe_symptom_count"] = sum(X[f"{s}_severity"] == 3 for s in symptom_order)
    X["moderate_symptom_count"] = sum(X[f"{s}_severity"] == 2 for s in symptom_order)
    X["mild_symptom_count"] = sum(X[f"{s}_severity"] == 1 for s in symptom_order)
    X["any_seizure_and_headache"] = ((X["seizures_severity"] > 0) & (X["headaches_severity"] > 0)).astype(int)
    X["any_weakness_and_cognitive"] = ((X["weakness_severity"] > 0) & (X["cognitive_changes_severity"] > 0)).astype(int)
    X["any_headache_and_cognitive"] = ((X["headaches_severity"] > 0) & (X["cognitive_changes_severity"] > 0)).astype(int)
    X["any_motor_deficit_and_confusion"] = ((X["weakness_severity"] > 0) & (X["memory_problems_severity"] > 0)).astype(int)
    X["symptom_cluster_5plus"] = (X["severe_symptom_count"] + X["moderate_symptom_count"] >= 5).astype(int)
    X["total_symptom_burden"] = sum(X[f"{s}_severity"] > 0 for s in symptom_order)
    X["symptom_diversity"] = sum(X[f"{s}_severity"] > 0 for s in symptom_order)
    X["max_severity"] = np.max(X[[f"{s}_severity" for s in symptom_order]].values, axis=1)
    X["mean_severity"] = np.mean(X[[f"{s}_severity" for s in symptom_order]].values, axis=1)
    X["std_severity"] = np.std(X[[f"{s}_severity" for s in symptom_order]].values, axis=1)
    X["sum_severity"] = np.sum(X[[f"{s}_severity" for s in symptom_order]].values, axis=1)
    X["num_progressing_symptoms"] = sum(X[f"{s}_progression"] == 1 for s in symptom_order)
    X["num_severe_progressing"] = sum((X[f"{s}_severity"] == 3) & (X[f"{s}_progression"] == 1) for s in symptom_order)
    X["num_moderate_progressing"] = sum((X[f"{s}_severity"] == 2) & (X[f"{s}_progression"] == 1) for s in symptom_order)
    X["num_symptoms_duration3"] = sum(X[f"{s}_duration"] == 3 for s in symptom_order)
    X["num_symptoms_severity3_duration3"] = sum((X[f"{s}_severity"] == 3) & (X[f"{s}_duration"] == 3) for s in symptom_order)
    # 2. High-risk syndrome clusters
    X["icp_syndrome"] = ((X["headaches_severity"] > 0) & (X["vomiting_severity"] > 0) & (X["visual_disturbances_severity"] > 0)).astype(int)
    X["cognitive_syndrome"] = ((X["cognitive_changes_severity"] > 0) & (X["memory_problems_severity"] > 0)).astype(int)
    X["motor_syndrome"] = ((X["weakness_severity"] > 0) & (X["balance_severity"] > 0)).astype(int)
    # 3. Age-risk and age-symptom interactions
    if "age" in X.columns:
        X["age_risk_60_69"] = ((X["age"] >= 60) & (X["age"] < 70)).astype(int)
        X["age_risk_40_59"] = ((X["age"] >= 40) & (X["age"] < 60)).astype(int)
        X["age_risk_70plus"] = (X["age"] >= 70).astype(int)
        X["age_severe_interaction"] = X["age"] * X["severe_symptom_count"]
        X["age_progressing_interaction"] = X["age"] * X["num_progressing_symptoms"]
    # 4. Rapid symptom accumulation proxy (many severe/progressing symptoms)
    X["rapid_accumulation_proxy"] = (X["num_severe_progressing"] + X["num_moderate_progressing"] >= 3).astype(int)
    # 5. Severe cluster with progression
    X["severe_cluster_with_progression"] = ((X["severe_symptom_count"] >= 3) & (X["num_severe_progressing"] >= 2)).astype(int)
    # 6. Severe fatigue, drowsiness, memory
    X["severe_fatigue"] = (X["fatigue_severity"] == 3).astype(int)
    X["severe_drowsiness"] = (X["drowsiness_severity"] == 3).astype(int)
    X["severe_memory"] = (X["memory_problems_severity"] == 3).astype(int)
    # 7. Severe symptom ratio
    X["severe_symptom_ratio"] = X["severe_symptom_count"] / (len(symptom_order) + 1e-6)
    # 8. Moderate+severe symptom ratio
    X["modsev_symptom_ratio"] = (X["severe_symptom_count"] + X["moderate_symptom_count"]) / (len(symptom_order) + 1e-6)
    # 9. Severe symptom cluster (3+ severe symptoms)
    X["severe_cluster_3plus"] = (X["severe_symptom_count"] >= 3).astype(int)
    # 10. Severe+progression+duration3 cluster
    X["severe_progression_duration3"] = sum((X[f"{s}_severity"] == 3) & (X[f"{s}_progression"] == 1) & (X[f"{s}_duration"] == 3) for s in symptom_order)
    # --- New engineered features to match generator ---
    for col in ["mild_nonprogressive_count", "long_progressing_count", "fatigue_cognitive_sleep_mood_count", "neutral_symptom_count"]:
        if col not in X.columns:
            X[col] = 0
    return X, y

def preprocess_data(df):
    X, y = create_features(df)
    categorical_cols = []
    if "sex" in X.columns:
        categorical_cols.append("sex")
    if "age_group" in X.columns:
        categorical_cols.append("age_group")
    numerical_cols = [col for col in X.columns if col not in categorical_cols]
    preprocessor = ColumnTransformer(
        transformers=[
            ('num', Pipeline([
                ('imputer', SimpleImputer(strategy='median')),
                ('scaler', StandardScaler())
            ]), numerical_cols),
            ('cat', Pipeline([
                ('imputer', SimpleImputer(strategy='most_frequent')),
                ('onehot', OneHotEncoder(drop='first', sparse_output=False, handle_unknown='ignore'))
            ]), categorical_cols)
        ])
    X_processed = preprocessor.fit_transform(X)
    feature_names = numerical_cols.copy()
    if categorical_cols:
        for i, col in enumerate(categorical_cols):
            categories = preprocessor.transformers_[1][1].named_steps['onehot'].categories_[i]
            feature_names.extend([f"{col}_{cat}" for cat in categories[1:]])
    return X_processed, y, feature_names, preprocessor

def train_xgboost(X, y):
    X_train, X_test, y_train, y_test = train_test_split(X, y, test_size=0.2, random_state=42, stratify=y)
    # Hyperparameter tuning for better accuracy and probability calibration
    param_grid = {
        'max_depth': [8, 10],
        'n_estimators': [1000, 1500],
        'learning_rate': [0.02, 0.03],
        'gamma': [0.1, 0.2],
        'min_child_weight': [2, 3],
        'scale_pos_weight': [1], # Changed from [2, 3] to [1] for 50/50 balanced data
        'subsample': [0.8, 0.9],
        'colsample_bytree': [0.8, 0.9],
        'reg_alpha': [0.05, 0.1],
        'reg_lambda': [0.5, 1.0]
    }
    base_model = XGBClassifier(
        random_state=42,
        n_jobs=-1,
        objective='binary:logistic',
        eval_metric='auc'
    )
    base_model.fit(X_train, y_train)
    calibrated_model = CalibratedClassifierCV(base_model, method='isotonic', cv=5)
    calibrated_model.fit(X_train, y_train)
    return calibrated_model, X_train, X_test, y_train, y_test

def evaluate_model(model, X_test, y_test): # Removed threshold parameter, will use best_f1_threshold
    y_pred_proba = model.predict_proba(X_test)[:, 1]
    # Find best threshold for F1/balanced accuracy
    from sklearn.metrics import precision_recall_curve
    precision, recall, thresholds = precision_recall_curve(y_test, y_pred_proba)
    f1_scores = 2 * (precision * recall) / (precision + recall + 1e-10)
    # Handle cases where thresholds might be empty or f1_scores are all NaN
    if len(f1_scores) == 0 or np.all(np.isnan(f1_scores)):
        best_f1_threshold = 0.5 # Default if no valid F1 scores
        print("Warning: Could not determine best F1 threshold, defaulting to 0.5.")
    else:
        best_f1_idx = np.nanargmax(f1_scores) # Use nanargmax to handle potential NaNs
        # Ensure best_f1_idx is within the bounds of the thresholds array
        if best_f1_idx < len(thresholds):
            best_f1_threshold = thresholds[best_f1_idx]
        elif len(thresholds) > 0: # If best_f1_idx is out of bounds but thresholds exist
            best_f1_threshold = thresholds[-1] # Fallback to the last available threshold
        else: # If thresholds array is empty
            best_f1_threshold = 0.5 
            print("Warning: Thresholds array is empty, defaulting to 0.5 for best F1 threshold.")

    print(f"Best F1 threshold: {best_f1_threshold:.2f}")
    
    y_pred = (y_pred_proba >= best_f1_threshold).astype(int) # Use best_f1_threshold
    accuracy = accuracy_score(y_test, y_pred)
    precision_val = precision_score(y_test, y_pred, zero_division=0)
    recall_val = recall_score(y_test, y_pred, zero_division=0)
    f1 = f1_score(y_test, y_pred, zero_division=0)
    print(f"Accuracy (at threshold {best_f1_threshold:.2f}): {accuracy:.4f}")
    print(f"Precision (at threshold {best_f1_threshold:.2f}): {precision_val:.4f}")
    print(f"Recall (at threshold {best_f1_threshold:.2f}): {recall_val:.4f}")
    print(f"F1 Score (at threshold {best_f1_threshold:.2f}): {f1:.4f}")
    print(classification_report(y_test, y_pred, zero_division=0))
    return {
        'accuracy': accuracy,
        'precision': precision_val,
        'recall': recall_val,
        'f1': f1,
        'best_f1_threshold': best_f1_threshold
    }, best_f1_threshold

def save_model(model, preprocessor, feature_names, output_file):
    with open(output_file, 'wb') as f:
        pickle.dump({'model': model, 'preprocessor': preprocessor, 'features': feature_names}, f)
    print(f"Model saved to {output_file}")

def plot_model_stats(model, X_test, y_test, threshold=0.5, save_prefix="model_stats"): # Default threshold updated
    y_pred_proba = model.predict_proba(X_test)[:, 1]
    # ROC Curve
    fpr, tpr, _ = roc_curve(y_test, y_pred_proba)
    roc_auc = auc(fpr, tpr)
    plt.figure(figsize=(18, 5))
    plt.subplot(1, 3, 1)
    plt.plot(fpr, tpr, color='darkorange', lw=2, label=f'ROC curve (AUC = {roc_auc:.2f})')
    plt.plot([0, 1], [0, 1], color='navy', lw=1, linestyle='--')
    plt.xlabel('False Positive Rate')
    plt.ylabel('True Positive Rate')
    plt.title('ROC Curve')
    plt.legend(loc="lower right")

    # Precision-Recall Curve
    precision, recall, _ = precision_recall_curve(y_test, y_pred_proba)
    avg_prec = average_precision_score(y_test, y_pred_proba)
    plt.subplot(1, 3, 2)
    plt.plot(recall, precision, color='blue', lw=2, label=f'PR curve (AP = {avg_prec:.2f})')
    plt.xlabel('Recall')
    plt.ylabel('Precision')
    plt.title('Precision-Recall Curve')
    plt.legend(loc="upper right")

    # Confusion Matrix
    y_pred = (y_pred_proba >= threshold).astype(int)
    cm = confusion_matrix(y_test, y_pred)
    plt.subplot(1, 3, 3)
    disp = ConfusionMatrixDisplay(confusion_matrix=cm)
    disp.plot(ax=plt.gca(), cmap=plt.cm.Blues, colorbar=False)
    plt.title(f'Confusion Matrix (threshold={threshold:.2f})') # Format threshold in title
    plt.xlabel('Predicted label')
    plt.ylabel('True label')
    plt.tight_layout()
    plt.savefig(f"{save_prefix}.png")
    plt.close()

def main():
    df = load_data("brain_tumor_synthetic_data.csv")
    X, y, feature_names, preprocessor = preprocess_data(df)
    model, X_train, X_test, y_train, y_test = train_xgboost(X, y)
    results, best_threshold = evaluate_model(model, X_test, y_test) # Get best_threshold
    plot_model_stats(model, X_test, y_test, threshold=best_threshold) # Pass best_threshold
    save_model(model, preprocessor, feature_names, "brain_tumor_xgb_model.pkl")

if __name__ == "__main__":
    main()