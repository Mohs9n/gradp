import pickle
import numpy as np
import pandas as pd

def validate_patient_data(patient_data):
    validated = patient_data.copy()
    validated['age'] = max(0, min(120, validated.get('age', 30)))
    validated['sex'] = validated.get('sex', 'male').lower()
    symptom_order = [
        "headaches", "seizures", "visual_disturbances", "vomiting",
        "cognitive_changes", "weakness", "balance", "difficulty_speaking",
        "memory_problems", "fatigue", "drowsiness", "pain",
        "disturbed_sleep", "distress", "sadness", "irritability", "dry_mouth"
    ]
    for key in symptom_order:
        for suffix in ['severity', 'duration', 'progression']:
            k = f"{key}_{suffix}"
            if k not in validated:
                validated[k] = 0
    if 'age_group' not in validated:
        age = validated['age']
        if age < 15:
            validated['age_group'] = '0-14'
        elif age < 41:
            validated['age_group'] = '15-40'
        elif age < 65:
            validated['age_group'] = '41-64'
        elif age < 85:
            validated['age_group'] = '65-84'
        else:
            validated['age_group'] = '85+'
    return validated

def create_features_for_pred(validated):
    symptom_order = [
        "headaches", "seizures", "visual_disturbances", "vomiting",
        "cognitive_changes", "weakness", "balance", "difficulty_speaking",
        "memory_problems", "fatigue", "drowsiness", "pain",
        "disturbed_sleep", "distress", "sadness", "irritability", "dry_mouth"
    ]
    row = validated.copy()
    # --- Advanced Feature Engineering (must match training exactly) ---
    row["severe_symptom_count"] = sum(validated.get(f"{s}_severity", 0) == 3 for s in symptom_order)
    row["moderate_symptom_count"] = sum(validated.get(f"{s}_severity", 0) == 2 for s in symptom_order)
    row["mild_symptom_count"] = sum(validated.get(f"{s}_severity", 0) == 1 for s in symptom_order)
    row["any_seizure_and_headache"] = int(validated.get("seizures_severity", 0) > 0 and validated.get("headaches_severity", 0) > 0)
    row["any_weakness_and_cognitive"] = int(validated.get("weakness_severity", 0) > 0 and validated.get("cognitive_changes_severity", 0) > 0)
    row["any_headache_and_cognitive"] = int(validated.get("headaches_severity", 0) > 0 and validated.get("cognitive_changes_severity", 0) > 0)
    row["any_motor_deficit_and_confusion"] = int(validated.get("weakness_severity", 0) > 0 and validated.get("memory_problems_severity", 0) > 0)
    row["symptom_cluster_5plus"] = int(row["severe_symptom_count"] + row["moderate_symptom_count"] >= 5)
    row["total_symptom_burden"] = sum(validated.get(f"{s}_severity", 0) > 0 for s in symptom_order)
    row["symptom_diversity"] = row["total_symptom_burden"]
    # Statistical aggregations
    severities = [validated.get(f"{s}_severity", 0) for s in symptom_order]
    row["max_severity"] = max(severities)
    row["mean_severity"] = np.mean(severities)
    row["std_severity"] = np.std(severities)
    row["sum_severity"] = sum(severities)
    # Progression/duration features
    row["num_progressing_symptoms"] = sum(validated.get(f"{s}_progression", 0) == 1 for s in symptom_order)
    row["num_severe_progressing"] = sum((validated.get(f"{s}_severity", 0) == 3) and (validated.get(f"{s}_progression", 0) == 1) for s in symptom_order)
    row["num_moderate_progressing"] = sum((validated.get(f"{s}_severity", 0) == 2) and (validated.get(f"{s}_progression", 0) == 1) for s in symptom_order)
    row["num_symptoms_duration3"] = sum(validated.get(f"{s}_duration", 0) == 3 for s in symptom_order)
    row["num_symptoms_severity3_duration3"] = sum((validated.get(f"{s}_severity", 0) == 3) and (validated.get(f"{s}_duration", 0) == 3) for s in symptom_order)
    # High-risk syndrome clusters
    row["icp_syndrome"] = int(validated.get("headaches_severity", 0) > 0 and validated.get("vomiting_severity", 0) > 0 and validated.get("visual_disturbances_severity", 0) > 0)
    row["cognitive_syndrome"] = int(validated.get("cognitive_changes_severity", 0) > 0 and validated.get("memory_problems_severity", 0) > 0)
    row["motor_syndrome"] = int(validated.get("weakness_severity", 0) > 0 and validated.get("balance_severity", 0) > 0)
    # Age-risk and age-symptom interactions
    age = validated.get("age", 0)
    row["age_risk_60_69"] = int(age >= 60 and age < 70)
    row["age_risk_40_59"] = int(age >= 40 and age < 60)
    row["age_risk_70plus"] = int(age >= 70)
    row["age_severe_interaction"] = age * row["severe_symptom_count"]
    row["age_progressing_interaction"] = age * row["num_progressing_symptoms"]
    # Rapid symptom accumulation proxy
    row["rapid_accumulation_proxy"] = int(row["num_severe_progressing"] + row["num_moderate_progressing"] >= 3)
    # Severe cluster with progression
    row["severe_cluster_with_progression"] = int(row["severe_symptom_count"] >= 3 and row["num_severe_progressing"] >= 2)
    # Severe fatigue, drowsiness, memory
    row["severe_fatigue"] = int(validated.get("fatigue_severity", 0) == 3)
    row["severe_drowsiness"] = int(validated.get("drowsiness_severity", 0) == 3)
    row["severe_memory"] = int(validated.get("memory_problems_severity", 0) == 3)
    # Severe symptom ratio
    row["severe_symptom_ratio"] = row["severe_symptom_count"] / (len(symptom_order) + 1e-6)
    # Moderate+severe symptom ratio
    row["modsev_symptom_ratio"] = (row["severe_symptom_count"] + row["moderate_symptom_count"]) / (len(symptom_order) + 1e-6)
    # Severe symptom cluster (3+ severe symptoms)
    row["severe_cluster_3plus"] = int(row["severe_symptom_count"] >= 3)
    # Severe+progression+duration3 cluster
    row["severe_progression_duration3"] = sum(
        (validated.get(f"{s}_severity", 0) == 3) and
        (validated.get(f"{s}_progression", 0) == 1) and
        (validated.get(f"{s}_duration", 0) == 3)
        for s in symptom_order
    )
    # --- New engineered features to match generator ---
    row["mild_nonprogressive_count"] = sum(
        (validated.get(f"{s}_severity", 0) == 1 and validated.get(f"{s}_progression", 0) == 0)
        for s in symptom_order
    )
    row["long_progressing_count"] = sum(
        (validated.get(f"{s}_duration", 0) == 3 and validated.get(f"{s}_progression", 0) == 1)
        for s in symptom_order
    )
    row["fatigue_cognitive_sleep_mood_count"] = sum(
        validated.get(f"{s}_severity", 0) > 0
        for s in ["fatigue", "cognitive_changes", "disturbed_sleep", "distress", "sadness", "irritability"]
    )
    # "Neutral" symptoms: long+progression, new seizure, new headache, mild non-progressive
    neutral_symptom_count = 0
    for s in symptom_order:
        sev = validated.get(f"{s}_severity", 0)
        dur = validated.get(f"{s}_duration", 0)
        prog = validated.get(f"{s}_progression", 0)
        if dur == 3 and prog == 1:
            neutral_symptom_count += 1
        if s == "seizures" and sev == 3 and dur == 1 and prog == 1:
            neutral_symptom_count += 1
        if s == "headaches" and sev == 3 and dur == 1 and prog == 1:
            neutral_symptom_count += 1
        if sev == 1 and prog == 0:
            neutral_symptom_count += 1
    row["neutral_symptom_count"] = neutral_symptom_count
    return row

def load_model_and_preprocessor(model_path="./saved_models/simp/brain_tumor_xgb_model.pkl"):
    with open(model_path, 'rb') as f:
        obj = pickle.load(f)
    return obj['model'], obj['preprocessor'], obj['features']

def preprocess_input(validated_data, feature_names, preprocessor):
    input_df = pd.DataFrame([validated_data])
    X_final = preprocessor.transform(input_df)
    return X_final

def predict_tumor_risk(patient_data):
    validated = validate_patient_data(patient_data)
    feat_row = create_features_for_pred(validated)
    model, preprocessor, feature_names = load_model_and_preprocessor()
    X_final = preprocess_input(feat_row, feature_names, preprocessor)
    symptom_order = [
        "headaches", "seizures", "visual_disturbances", "vomiting",
        "cognitive_changes", "weakness", "balance", "difficulty_speaking",
        "memory_problems", "fatigue", "drowsiness", "pain",
        "disturbed_sleep", "distress", "sadness", "irritability", "dry_mouth"
    ]
    all_symptoms_zero = all(
        validated.get(f"{symptom}_severity", 0) == 0 and
        validated.get(f"{symptom}_duration", 0) == 0 and
        validated.get(f"{symptom}_progression", 0) == 0
        for symptom in symptom_order
    )
    if all_symptoms_zero:
        prob = 0.0
    else:
        prob = model.predict_proba(X_final)[0, 1]
    # Use higher thresholds for risk categories
    if prob >= 0.7:
        risk = "high"
    elif prob >= 0.4:
        risk = "moderate"
    else:
        risk = "very low"
    if prob > 0.95:
        print("⚠️  Warning: Extremely high probability. This is rare in real clinical settings.")
    return {
        "probability": float(prob),
        "risk": risk,
        "validated_input": validated
    }

if __name__ == "__main__":
    # Example usage: array of patients
    patients = [
        # All symptoms at max severity/duration, progression=1
        {
            "age": 65,
            "sex": "male",
            "age_group": "65-84",
            # Standardized symptom order:
            "headaches_severity": 3, "headaches_duration": 3, "headaches_progression": 1,
            "seizures_severity": 3, "seizures_duration": 3, "seizures_progression": 1,
            "visual_disturbances_severity": 3, "visual_disturbances_duration": 3, "visual_disturbances_progression": 1,
            "vomiting_severity": 3, "vomiting_duration": 3, "vomiting_progression": 1,
            "cognitive_changes_severity": 3, "cognitive_changes_duration": 3, "cognitive_changes_progression": 1,
            "weakness_severity": 3, "weakness_duration": 3, "weakness_progression": 1,
            "balance_severity": 3, "balance_duration": 3, "balance_progression": 1,
            "difficulty_speaking_severity": 3, "difficulty_speaking_duration": 3, "difficulty_speaking_progression": 1,
            "memory_problems_severity": 3, "memory_problems_duration": 3, "memory_problems_progression": 1,
            "fatigue_severity": 3, "fatigue_duration": 3, "fatigue_progression": 1,
            "drowsiness_severity": 3, "drowsiness_duration": 3, "drowsiness_progression": 1,
            "pain_severity": 3, "pain_duration": 3, "pain_progression": 1,
            "disturbed_sleep_severity": 3, "disturbed_sleep_duration": 3, "disturbed_sleep_progression": 1,
            "distress_severity": 3, "distress_duration": 3, "distress_progression": 1,
            "sadness_severity": 3, "sadness_duration": 3, "sadness_progression": 1,
            "irritability_severity": 3, "irritability_duration": 3, "irritability_progression": 1,
            "dry_mouth_severity": 3, "dry_mouth_duration": 3, "dry_mouth_progression": 1
        },
        {
            "age": 65,
            "sex": "male",
            "age_group": "65-84",
            # Standardized symptom order:
            "headaches_severity": 2, "headaches_duration": 2, "headaches_progression": 1,
            "seizures_severity": 0, "seizures_duration": 0, "seizures_progression": 0,
            "visual_disturbances_severity": 2, "visual_disturbances_duration": 1, "visual_disturbances_progression": 1,
            "vomiting_severity": 1, "vomiting_duration": 1, "vomiting_progression": 1,
            "cognitive_changes_severity": 0, "cognitive_changes_duration": 0, "cognitive_changes_progression": 0,
            "weakness_severity": 3, "weakness_duration": 2, "weakness_progression": 0,
            "balance_severity": 1, "balance_duration": 1, "balance_progression": 0,
            "difficulty_speaking_severity": 0, "difficulty_speaking_duration": 0, "difficulty_speaking_progression": 0,
            "memory_problems_severity": 2, "memory_problems_duration": 1, "memory_problems_progression": 0,
            "fatigue_severity": 2, "fatigue_duration": 1, "fatigue_progression": 0,
            "drowsiness_severity": 1, "drowsiness_duration": 1, "drowsiness_progression": 0,
            "pain_severity": 2, "pain_duration": 2, "pain_progression": 0,
            "disturbed_sleep_severity": 0, "disturbed_sleep_duration": 0, "disturbed_sleep_progression": 0,
            "distress_severity": 0, "distress_duration": 0, "distress_progression": 0,
            "sadness_severity": 2, "sadness_duration": 1, "sadness_progression": 0,
            "irritability_severity": 0, "irritability_duration": 0, "irritability_progression": 0,
            "dry_mouth_severity": 1, "dry_mouth_duration": 1, "dry_mouth_progression": 1
        },
        {
            "age": 65,
            "sex": "male",
            "age_group": "65-84",
            # Standardized symptom order:
            "headaches_severity": 2, "headaches_duration": 1, "headaches_progression": 1,
            "seizures_severity": 0, "seizures_duration": 0, "seizures_progression": 0,
            "visual_disturbances_severity": 2, "visual_disturbances_duration": 1, "visual_disturbances_progression": 1,
            "vomiting_severity": 0, "vomiting_duration": 0, "vomiting_progression": 0,
            "cognitive_changes_severity": 0, "cognitive_changes_duration": 0, "cognitive_changes_progression": 0,
            "weakness_severity": 0, "weakness_duration": 0, "weakness_progression": 0,
            "balance_severity": 2, "balance_duration": 1, "balance_progression": 0,
            "difficulty_speaking_severity": 0, "difficulty_speaking_duration": 0, "difficulty_speaking_progression": 0,
            "memory_problems_severity": 1, "memory_problems_duration": 1, "memory_problems_progression": 0,
            "fatigue_severity": 1, "fatigue_duration": 1, "fatigue_progression": 0,
            "drowsiness_severity": 3, "drowsiness_duration": 1, "drowsiness_progression": 0,
            "pain_severity": 1, "pain_duration": 1, "pain_progression": 0,
            "disturbed_sleep_severity": 0, "disturbed_sleep_duration": 0, "disturbed_sleep_progression": 0,
            "distress_severity": 2, "distress_duration": 2, "distress_progression": 0,
            "sadness_severity": 1, "sadness_duration": 1, "sadness_progression": 0,
            "irritability_severity": 0, "irritability_duration": 0, "irritability_progression": 0,
            "dry_mouth_severity": 3, "dry_mouth_duration": 2, "dry_mouth_progression": 0
        },
        # All symptoms at zero
        {
            "age": 65,
            "sex": "male",
            "age_group": "65-84",
            # Standardized symptom order:
            "headaches_severity": 0, "headaches_duration": 0, "headaches_progression": 0,
            "seizures_severity": 0, "seizures_duration": 0, "seizures_progression": 0,
            "visual_disturbances_severity": 0, "visual_disturbances_duration": 0, "visual_disturbances_progression": 0,
            "vomiting_severity": 0, "vomiting_duration": 0, "vomiting_progression": 0,
            "cognitive_changes_severity": 0, "cognitive_changes_duration": 0, "cognitive_changes_progression": 0,
            "weakness_severity": 0, "weakness_duration": 0, "weakness_progression": 0,
            "balance_severity": 0, "balance_duration": 0, "balance_progression": 0,
            "difficulty_speaking_severity": 0, "difficulty_speaking_duration": 0, "difficulty_speaking_progression": 0,
            "memory_problems_severity": 0, "memory_problems_duration": 0, "memory_problems_progression": 0,
            "fatigue_severity": 0, "fatigue_duration": 0, "fatigue_progression": 0,
            "drowsiness_severity": 0, "drowsiness_duration": 0, "drowsiness_progression": 0,
            "pain_severity": 0, "pain_duration": 0, "pain_progression": 0,
            "disturbed_sleep_severity": 0, "disturbed_sleep_duration": 0, "disturbed_sleep_progression": 0,
            "distress_severity": 0, "distress_duration": 0, "distress_progression": 0,
            "sadness_severity": 0, "sadness_duration": 0, "sadness_progression": 0,
            "irritability_severity": 0, "irritability_duration": 0, "irritability_progression": 0,
            "dry_mouth_severity": 0, "dry_mouth_duration": 0, "dry_mouth_progression": 0
        },
        # Moderate probability example: moderate symptoms, some progression, not all severe
        {
            "age": 55,
            "sex": "female",
            "age_group": "41-64",
            "headaches_severity": 2, "headaches_duration": 2, "headaches_progression": 1,
            "seizures_severity": 3, "seizures_duration": 2, "seizures_progression": 1,
            "visual_disturbances_severity": 1, "visual_disturbances_duration": 1, "visual_disturbances_progression": 0,
            "vomiting_severity": 2, "vomiting_duration": 2, "vomiting_progression": 1,
            "cognitive_changes_severity": 0, "cognitive_changes_duration": 0, "cognitive_changes_progression": 0,
            "weakness_severity": 1, "weakness_duration": 1, "weakness_progression": 0,
            "balance_severity": 0, "balance_duration": 0, "balance_progression": 0,
            "difficulty_speaking_severity": 0, "difficulty_speaking_duration": 0, "difficulty_speaking_progression": 0,
            "memory_problems_severity": 1, "memory_problems_duration": 1, "memory_problems_progression": 0,
            "fatigue_severity": 2, "fatigue_duration": 2, "fatigue_progression": 1,
            "drowsiness_severity": 1, "drowsiness_duration": 1, "drowsiness_progression": 0,
            "pain_severity": 1, "pain_duration": 1, "pain_progression": 0,
            "disturbed_sleep_severity": 0, "disturbed_sleep_duration": 0, "disturbed_sleep_progression": 0,
            "distress_severity": 0, "distress_duration": 0, "distress_progression": 0,
            "sadness_severity": 0, "sadness_duration": 0, "sadness_progression": 0,
            "irritability_severity": 0, "irritability_duration": 0, "irritability_progression": 0,
            "dry_mouth_severity": 0, "dry_mouth_duration": 0, "dry_mouth_progression": 0
        }
    ]
    for idx, patient in enumerate(patients):
        result = predict_tumor_risk(patient)
        print(f"Patient {idx+1} Prediction:")
        print(f"  Probability: {result['probability']*100:.2f}%")
        print(f"  Risk: {result['risk']}")
        print()