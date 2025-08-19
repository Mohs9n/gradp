import pickle
import numpy as np
import pandas as pd
from sklearn.preprocessing import PolynomialFeatures, StandardScaler, OneHotEncoder
from sklearn.compose import ColumnTransformer
from sklearn.impute import SimpleImputer
from sklearn.pipeline import Pipeline
import xgboost as xgb
from pathlib import Path
import traceback

def validate_patient_data(patient_data):
    """Validate patient data (unchanged from original)"""
    validated_data = patient_data.copy()
    
    if 'age' not in validated_data:
        raise ValueError("Patient data must include 'age'")
    if 'sex' not in validated_data:
        raise ValueError("Patient data must include 'sex'")
    
    validated_data['age'] = max(0, min(120, validated_data.get('age', 30)))
    
    if validated_data['sex'].lower() not in ['male', 'female']:
        validated_data['sex'] = 'male'
    
    symptom_bases = set()
    for key in patient_data.keys():
        if '_severity' in key:
            symptom_bases.add(key.replace('_severity', ''))
        elif '_duration' in key:
            symptom_bases.add(key.replace('_duration', ''))
        elif '_progression' in key:
            symptom_bases.add(key.replace('_progression', ''))
    
    for symptom in symptom_bases:
        severity_key = f"{symptom}_severity"
        if severity_key in validated_data:
            validated_data[severity_key] = max(0, min(3, validated_data[severity_key]))
        
        duration_key = f"{symptom}_duration"
        if duration_key in validated_data:
            validated_data[duration_key] = max(0, min(3, validated_data[duration_key]))
        
        progression_key = f"{symptom}_progression"
        if progression_key in validated_data:
            validated_data[progression_key] = 1 if validated_data[progression_key] >= 1 else 0
    
    return validated_data

def load_trained_resources():
    """Load both models and feature importance data"""
    try:
        feature_importance_path = "./saved_models/simp/feature_importance.csv"
        feature_importance_df = pd.read_csv(feature_importance_path)
        feature_names = feature_importance_df['Feature'].tolist()
        
        # Load ensemble model
        ensemble_path = "./saved_models/simp/highly_improved_brain_tumor_ensemble_model.pkl"
        with open(ensemble_path, 'rb') as f:
            ensemble_model = pickle.load(f)
            
        # Load XGBoost model
        xgb_path = "./saved_models/simp/highly_improved_brain_tumor_xgb_model.json"
        xgb_model = xgb.Booster()
        xgb_model.load_model(xgb_path)
            
        return ensemble_model, xgb_model, feature_names, feature_importance_df
    
    except Exception as e:
        print(f"Error loading models: {e}")
        raise

def preprocess_input(input_dict, original_columns):
    """Preprocess input (unchanged from original)"""
    input_df = pd.DataFrame([input_dict])
    
    for col in original_columns:
        if col not in input_df.columns and col != 'tumor_present':
            if col.endswith(('_severity', '_duration', '_progression')):
                input_df[col] = 0
            elif col == 'age':
                input_df[col] = 30
            elif col == 'sex':
                input_df[col] = 'male'
            elif col == 'age_group':
                if 'age' in input_dict:
                    age = input_dict['age']
                    if age <= 15:
                        input_df[col] = '15-40'
                    elif age <= 40:
                        input_df[col] = '40-65'
                    elif age <= 65:
                        input_df[col] = '65-85'
                    elif age <= 85:
                        input_df[col] = '85+'
                else:
                    input_df[col] = '15-40'
    
    input_df = input_df[original_columns]
    return input_df

def apply_preprocessing_pipeline(input_df):
    """Apply preprocessing (unchanged from original)"""
    categorical_cols = ["sex", "age_group"]
    numerical_cols = [col for col in input_df.columns if col not in categorical_cols + ['tumor_present']]
    
    preprocessor = ColumnTransformer(
        transformers=[
            ('num', Pipeline([
                ('imputer', SimpleImputer(strategy='median')),
                ('scaler', StandardScaler())
            ]), numerical_cols),
            ('cat', Pipeline([
                ('imputer', SimpleImputer(strategy='most_frequent')),
                ('onehot', OneHotEncoder(drop='first', sparse_output=False))
            ]), categorical_cols)
        ])
    
    X_processed = preprocessor.fit_transform(input_df)
    
    onehot_features = []
    for i, col in enumerate(categorical_cols):
        categories = preprocessor.transformers_[1][1].named_steps['onehot'].categories_[i]
        onehot_features.extend([f"{col}_{cat}" for cat in categories[1:]])
    
    feature_names = numerical_cols + onehot_features
    
    return X_processed, feature_names

def engineer_features(X_processed, feature_names, original_df):
    """Feature engineering (unchanged from original)"""
    features_dict = {}
    
    X_df = pd.DataFrame(X_processed, columns=feature_names)
    features_dict.update(X_df.to_dict('series'))
    
    symptom_cols = [col for col in original_df.columns if col.endswith("_severity")]
    progression_cols = [col for col in original_df.columns if col.endswith("_progression")]
    
    df_symptom_count = (original_df[symptom_cols] > 0).sum(axis=1)
    features_dict["symptom_count"] = df_symptom_count
    
    df_severe_symptom_count = (original_df[symptom_cols] >= 2).sum(axis=1)
    features_dict["severe_symptom_count"] = df_severe_symptom_count
    
    df_progression_count = original_df[progression_cols].sum(axis=1)
    features_dict["progression_count"] = df_progression_count
    
    # 2. Weighted symptom score
    symptom_weights = {
        "headaches": 0.95, "seizures": 0.98, "visual_disturbances": 0.90, "vomiting": 0.85,
        "cognitive_changes": 0.85, "balance": 0.80, "weakness": 0.75, "memory_problems": 0.75,
        "difficulty_speaking": 0.80, "fatigue": 0.45, "drowsiness": 0.55, "disturbed_sleep": 0.35,
        "distress": 0.25, "sadness": 0.25, "pain": 0.55, "irritability": 0.35, "dry_mouth": 0.15
    }
    
    weighted_score = 0
    for symptom, weight in symptom_weights.items():
        if f"{symptom}_severity" in original_df.columns:
            weighted_score += original_df[f"{symptom}_severity"] * weight
    features_dict["weighted_symptom_score"] = weighted_score
    
    # 3. Polynomial age features
    features_dict["age_squared"] = original_df["age"] ** 2
    features_dict["age_cubed"] = original_df["age"] ** 3
    features_dict["log_age"] = np.log1p(original_df["age"])
    features_dict["sqrt_age"] = np.sqrt(original_df["age"])
    
    # 4. Weighted duration score
    duration_cols = [col for col in original_df.columns if col.endswith("_duration")]
    weighted_duration = 0
    for symptom, weight in symptom_weights.items():
        if f"{symptom}_duration" in original_df.columns:
            weighted_duration += original_df[f"{symptom}_duration"] * weight
    features_dict["weighted_duration_score"] = weighted_duration
    
    # 5. Severity-Duration-Progression combined features
    for symptom in symptom_weights.keys():
        if all(f"{symptom}_{attr}" in original_df.columns for attr in ["severity", "duration", "progression"]):
            features_dict[f"{symptom}_combined"] = (
                original_df[f"{symptom}_severity"] * 
                original_df[f"{symptom}_duration"] * 
                (original_df[f"{symptom}_progression"] + 1)
            )
            features_dict[f"{symptom}_exp_combined"] = (
                original_df[f"{symptom}_severity"] ** 2 * 
                original_df[f"{symptom}_duration"] * 
                (original_df[f"{symptom}_progression"] * 2 + 1)
            )
    
    # 6. Symptom clusters
    icp_symptoms = ["headaches", "vomiting", "visual_disturbances"]
    focal_symptoms = ["weakness", "difficulty_speaking", "balance", "seizures"]
    cognitive_symptoms = ["memory_problems", "cognitive_changes"]
    
    features_dict["icp_symptom_score"] = sum(original_df[f"{s}_severity"] for s in icp_symptoms if f"{s}_severity" in original_df.columns)
    features_dict["focal_symptom_score"] = sum(original_df[f"{s}_severity"] for s in focal_symptoms if f"{s}_severity" in original_df.columns)
    features_dict["cognitive_symptom_score"] = sum(original_df[f"{s}_severity"] for s in cognitive_symptoms if f"{s}_severity" in original_df.columns)
    
    # Weighted cluster scores
    features_dict["weighted_icp_score"] = sum(original_df[f"{s}_severity"] * symptom_weights[s] for s in icp_symptoms if f"{s}_severity" in original_df.columns)
    features_dict["weighted_focal_score"] = sum(original_df[f"{s}_severity"] * symptom_weights[s] for s in focal_symptoms if f"{s}_severity" in original_df.columns)
    features_dict["weighted_cognitive_score"] = sum(original_df[f"{s}_severity"] * symptom_weights[s] for s in cognitive_symptoms if f"{s}_severity" in original_df.columns)
    
    # 7. Ratio features
    features_dict["severe_to_total_ratio"] = df_severe_symptom_count / df_symptom_count.replace(0, 1)
    features_dict["progression_to_symptom_ratio"] = df_progression_count / df_symptom_count.replace(0, 1)
    features_dict["icp_to_total_ratio"] = features_dict["icp_symptom_score"] / df_symptom_count.replace(0, 1)
    features_dict["focal_to_total_ratio"] = features_dict["focal_symptom_score"] / df_symptom_count.replace(0, 1)
    features_dict["cognitive_to_total_ratio"] = features_dict["cognitive_symptom_score"] / df_symptom_count.replace(0, 1)
    
    # 8. Age-symptom interactions
    for symptom in ["headaches", "seizures", "visual_disturbances", "vomiting", "cognitive_changes"]:
        if f"{symptom}_severity" in original_df.columns:
            features_dict[f"age_{symptom}_interaction"] = original_df["age"] * original_df[f"{symptom}_severity"]
            features_dict[f"age_squared_{symptom}_interaction"] = (original_df["age"]**2) * original_df[f"{symptom}_severity"]
    
    # 9. Key symptom severity-duration products
    key_symptoms = ["headaches", "seizures", "visual_disturbances", "vomiting", "weakness", 
                   "cognitive_changes", "memory_problems", "difficulty_speaking"]
    for symptom in key_symptoms:
        if f"{symptom}_severity" in original_df.columns and f"{symptom}_duration" in original_df.columns:
            features_dict[f"{symptom}_severity_duration"] = original_df[f"{symptom}_severity"] * original_df[f"{symptom}_duration"]
    
    # 10. High-risk symptom interactions
    high_risk_combinations = [
        ("headaches", "seizures"), ("headaches", "vomiting"), ("seizures", "visual_disturbances"),
        ("cognitive_changes", "memory_problems"), ("weakness", "balance"), 
        ("visual_disturbances", "difficulty_speaking"), ("headaches", "cognitive_changes"),
        ("seizures", "memory_problems"), ("vomiting", "balance"), ("headaches", "visual_disturbances"),
        ("seizures", "difficulty_speaking"), ("memory_problems", "difficulty_speaking")
    ]
    
    for sym1, sym2 in high_risk_combinations:
        if f"{sym1}_severity" in original_df.columns and f"{sym2}_severity" in original_df.columns:
            features_dict[f"{sym1}_{sym2}_interaction"] = original_df[f"{sym1}_severity"] * original_df[f"{sym2}_severity"]
            features_dict[f"{sym1}_{sym2}_squared_interaction"] = (original_df[f"{sym1}_severity"] * original_df[f"{sym2}_severity"])**2
    
    # 11. Age risk group
    age_risk = np.zeros(len(original_df))       
    age_risk[(original_df["age"] >= 15) & (original_df["age"] < 40)] = 1
    age_risk[(original_df["age"] >= 40) & (original_df["age"] < 65)] = 2
    age_risk[(original_df["age"] >= 65) & (original_df["age"] < 85)] = 3
    age_risk[original_df["age"] >= 85] = 4
    features_dict["age_risk_group"] = age_risk
    
    # 12. Sex-symptom interactions
    sex_is_male = (original_df["sex"] == "male").astype(int)
    for symptom in key_symptoms:
        if f"{symptom}_severity" in original_df.columns:
            features_dict[f"{symptom}_male_interaction"] = sex_is_male * original_df[f"{symptom}_severity"]
    
    # 13. Total scores
    features_dict["total_severity_score"] = original_df[symptom_cols].sum(axis=1)
    features_dict["total_duration_score"] = original_df[duration_cols].sum(axis=1)
    features_dict["progression_ratio"] = df_progression_count / df_symptom_count.replace(0, 1)
    
    # 14. Log transforms
    for col in ["total_severity_score", "total_duration_score", "weighted_symptom_score"]:
        features_dict[f"log_{col}"] = np.log1p(features_dict[col])
    
    # 15. Three-way interactions
    if all(f"{s}_severity" in original_df.columns for s in ["headaches", "seizures", "visual_disturbances"]):
        features_dict["headaches_seizures_visual_interaction"] = (
            original_df["headaches_severity"] * original_df["seizures_severity"] * original_df["visual_disturbances_severity"]
        )
    
    # 16. Symptom count by severity
    for severity in [1, 2, 3]:
        features_dict[f"symptom_count_severity_{severity}"] = (original_df[symptom_cols] == severity).sum(axis=1)
    
    # 17. Symptom variance and entropy
    symptom_values = original_df[symptom_cols].values
    symptom_variance = np.var(symptom_values, axis=1, where=(symptom_values > 0))
    features_dict["symptom_variance"] = np.nan_to_num(symptom_variance)
    
    def calculate_entropy(row):
        values = row[row > 0]
        if len(values) == 0:
            return 0
        counts = np.bincount(values.astype(int))[1:]  # Skip 0
        probs = counts / len(values)
        return -np.sum(probs * np.log2(probs + 1e-10))
    
    features_dict["symptom_entropy"] = original_df[symptom_cols].apply(calculate_entropy, axis=1)
    
    # 18. Age-sex interaction
    features_dict["age_sex_interaction"] = original_df["age"] * sex_is_male
    
    # 19. Polynomial interactions of key features
    poly = PolynomialFeatures(degree=2, include_bias=False, interaction_only=True)
    key_features = ["weighted_symptom_score", "icp_symptom_score", "focal_symptom_score", 
                    "cognitive_symptom_score", "symptom_count", "progression_count"]
    
    if len(key_features) > 0:
        # Create a temporary DataFrame for the key features
        key_feature_data = {k: features_dict[k] for k in key_features if k in features_dict}
        if len(key_feature_data) >= 2:  # Need at least 2 features for interactions
            key_feature_df = pd.DataFrame(key_feature_data)
            poly_features = poly.fit_transform(key_feature_df)
            poly_feature_names = poly.get_feature_names_out(list(key_feature_data.keys()))
            
            for i, name in enumerate(poly_feature_names):
                if ' ' in name:  # Only interaction terms contain spaces
                    features_dict[f"poly_{name.replace(' ', '_')}"] = poly_features[:, i]
    
    engineered_df = pd.DataFrame(features_dict)
    return engineered_df.values, engineered_df.columns.tolist()

def predict_tumor_risk(patient_data):
    """Make predictions with both models"""
    try:
        print("Validating input data...")
        validated_data = validate_patient_data(patient_data)
        
        original_columns = [
            'age', 'sex', 'age_group',
            'headaches_severity', 'headaches_duration', 'headaches_progression',
            'seizures_severity', 'seizures_duration', 'seizures_progression',
            'visual_disturbances_severity', 'visual_disturbances_duration', 'visual_disturbances_progression',
            'vomiting_severity', 'vomiting_duration', 'vomiting_progression',
            'cognitive_changes_severity', 'cognitive_changes_duration', 'cognitive_changes_progression',
            'balance_severity', 'balance_duration', 'balance_progression',
            'weakness_severity', 'weakness_duration', 'weakness_progression',
            'memory_problems_severity', 'memory_problems_duration', 'memory_problems_progression',
            'difficulty_speaking_severity', 'difficulty_speaking_duration', 'difficulty_speaking_progression',
            'fatigue_severity', 'fatigue_duration', 'fatigue_progression',
            'drowsiness_severity', 'drowsiness_duration', 'drowsiness_progression',
            'disturbed_sleep_severity', 'disturbed_sleep_duration', 'disturbed_sleep_progression',
            'distress_severity', 'distress_duration', 'distress_progression',
            'sadness_severity', 'sadness_duration', 'sadness_progression',
            'pain_severity', 'pain_duration', 'pain_progression',
            'irritability_severity', 'irritability_duration', 'irritability_progression',
            'dry_mouth_severity', 'dry_mouth_duration', 'dry_mouth_progression'
        ]
        
        print("Loading models and feature importance...")
        ensemble_model, xgb_model, feature_names, feature_importance_df = load_trained_resources()
        
        print("Preprocessing input data...")
        input_df = preprocess_input(validated_data, original_columns)
        X_processed, processed_feature_names = apply_preprocessing_pipeline(input_df)
        
        print("Engineering features...")
        X_engineered, engineered_feature_names = engineer_features(X_processed, processed_feature_names, input_df)
        
        print("Aligning features...")
        X_final = np.zeros((1, len(feature_names)))
        feature_index_map = {name: idx for idx, name in enumerate(feature_names)}
        
        engineered_df = pd.DataFrame(X_engineered, columns=engineered_feature_names)
        for feature in engineered_feature_names:
            if feature in feature_index_map:
                X_final[0, feature_index_map[feature]] = engineered_df[feature].values[0]
        
        missing_features = set(feature_names) - set(engineered_feature_names)
        
        print("Making predictions...")
        # Ensemble model prediction
        ensemble_prob = ensemble_model.predict_proba(X_final)[0, 1]
        
        # XGBoost model prediction
        dmatrix = xgb.DMatrix(X_final, feature_names=feature_names)
        xgb_prob = xgb_model.predict(dmatrix)[0]
        
        def get_risk_category(prob):
            if prob >= 0.6:
                return "high", "high probability of brain tumor presence"
            elif prob >= 0.2:
                return "moderate", "moderate probability, further evaluation needed"
            else:
                return "very low", "low probability"
        
        ensemble_risk, ensemble_explanation = get_risk_category(ensemble_prob)
        xgb_risk, xgb_explanation = get_risk_category(xgb_prob)
        
        # Get top contributing factors
        important_factors = []
        if not feature_importance_df.empty:
            top_features = feature_importance_df.nlargest(5, 'Importance')
            important_factors = [
                {
                    "feature": row['Feature'],
                    "importance": float(row['Importance']),
                    "value": float(X_final[0, feature_index_map[row['Feature']]]) if row['Feature'] in feature_index_map else 0.0
                }
                for _, row in top_features.iterrows()
            ]
        
        return {
            "ensemble_probability": float(ensemble_prob),
            "xgb_probability": float(xgb_prob),
            "ensemble_risk": ensemble_risk,
            "xgb_risk": xgb_risk,
            "explanations": {
                "ensemble": ensemble_explanation,
                "xgb": xgb_explanation
            },
            "important_factors": important_factors,
            "features_used": feature_names,
            "features_missing": list(missing_features),
            "validated_input": validated_data,
            "models_used": ["Ensemble", "XGBoost"]
        }
    
    except Exception as e:
        error_info = {
            "error": str(e),
            "message": "Prediction failed",
            "traceback": traceback.format_exc()
        }
        print(f"Prediction error: {error_info}")
        return error_info

if __name__ == "__main__":
    # Example patient data (unchanged)
    patient = {
        "age": 65,
        "sex": "male",
        "age_group": "65-84",
        "headaches_severity": 3,
        "headaches_duration": 3,
        "headaches_progression": 1,
        "weakness_severity": 2,
        "weakness_duration": 2,
        "weakness_progression": 1,
        "seizures_severity": 2,
        "seizures_duration": 1,
        "seizures_progression": 0,
        "vomiting_severity": 1,
        "vomiting_duration": 1,
        "vomiting_progression": 0,
        "fatigue_severity": 2,
        "fatigue_duration": 2,
        "fatigue_progression": 0,
        "drowsiness_severity": 1,
        "drowsiness_duration": 1,
        "drowsiness_progression": 0,
        "memory_problems_severity": 0,
        "memory_problems_duration": 0,
        "memory_problems_progression": 0,
        "cognitive_changes_severity": 1,
        "cognitive_changes_duration": 1,
        "cognitive_changes_progression": 0,
        "visual_disturbances_severity": 2,
        "visual_disturbances_duration": 2,
        "visual_disturbances_progression": 1,
        "balance_severity": 1,
        "balance_duration": 1,
        "balance_progression": 0,
        "disturbed_sleep_severity": 0,
        "disturbed_sleep_duration": 0,
        "disturbed_sleep_progression": 0,
        "distress_severity": 0,
        "distress_duration": 0,
        "distress_progression": 0,
        "sadness_severity": 0,
        "sadness_duration": 0,
        "sadness_progression": 0,
        "pain_severity": 1,
        "pain_duration": 1,
        "pain_progression": 0,
        "irritability_severity": 0,
        "irritability_duration": 0,
        "irritability_progression": 0,
        "difficulty_speaking_severity": 0,
        "difficulty_speaking_duration": 0,
        "difficulty_speaking_progression": 0,
        "dry_mouth_severity": 0,
        "dry_mouth_duration": 0,
        "dry_mouth_progression": 0
    }
    
    result = predict_tumor_risk(patient)
    print("\nPrediction Results:")
    print(f"Ensemble Probability: {result['ensemble_probability']:.4f} ({result['ensemble_risk']})")
    print(f"XGBoost Probability: {result['xgb_probability']:.4f} ({result['xgb_risk']})")
    print("\nExplanations:")
    print(f"Ensemble: {result['explanations']['ensemble']}")
    print(f"XGBoost: {result['explanations']['xgb']}")
    print("\nTop Contributing Factors:")
    for factor in result['important_factors']:
        print(f"- {factor['feature']}: {factor['importance']:.6f}")
    print(f"\nTotal Features Used: {len(result['features_used'])}")