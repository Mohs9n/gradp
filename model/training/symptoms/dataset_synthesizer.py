import numpy as np
import pandas as pd

def generate_research_based_synthetic_data(num_samples=50000, output_file="brain_tumor_synthetic_data.csv"):
    """
    Generate a highly realistic synthetic brain tumor dataset based on comprehensive research.
    Symptom prevalence, severity, duration, and progression distributions are based on published studies.
    Age and sex distributions are based on epidemiological data.
    """
    print(f"Generating {num_samples} research-based samples...")

    # Symptom prevalence, severity, duration, progression, and weights (from research)
    symptom_data = {
        "headaches": {
            "prevalence": 0.53,
            "tumor_importance": 0.09,
            "weight": 0.5,  # low PPV, high prevalence
            "severity_dist": {1: 0.25, 2: 0.50, 3: 0.25},
            "duration_dist": {1: 0.30, 2: 0.50, 3: 0.20},
            "progression_prob": 0.25
        },
        "seizures": {
            "prevalence": 0.38,
            "tumor_importance": 1.6,
            "weight": 2.0,  # highest PPV
            "severity_dist": {1: 0.15, 2: 0.35, 3: 0.50},
            "duration_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "progression_prob": 0.60
        },
        "visual_disturbances": {
            "prevalence": 0.38,
            "tumor_importance": 0.035,
            "weight": 0.7,  # moderate
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.30, 2: 0.50, 3: 0.20},
            "progression_prob": 0.20
        },
        "vomiting": {
            "prevalence": 0.32,
            "tumor_importance": 0.05,
            "weight": 0.6,  # moderate
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.40, 2: 0.40, 3: 0.20},
            "progression_prob": 0.10
        },
        "cognitive_changes": {
            "prevalence": 0.30,
            "tumor_importance": 1.4,
            "weight": 1.5,  # high
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "progression_prob": 0.40
        },
        "weakness": {
            "prevalence": 0.60,
            "tumor_importance": 1.5,
            "weight": 1.5,  # high
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "progression_prob": 0.50
        },
        "balance": {
            "prevalence": 0.40,
            "tumor_importance": 0.5,
            "weight": 1.0,  # moderate-high
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.30, 2: 0.50, 3: 0.20},
            "progression_prob": 0.20
        },
        "difficulty_speaking": {
            "prevalence": 0.16,
            "tumor_importance": 0.5,
            "weight": 1.0,  # moderate-high
            "severity_dist": {1: 0.10, 2: 0.40, 3: 0.50},
            "duration_dist": {1: 0.30, 2: 0.50, 3: 0.20},
            "progression_prob": 0.20
        },
        "memory_problems": {
            "prevalence": 0.25,
            "tumor_importance": 0.036,
            "weight": 0.7,  # moderate
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.30, 2: 0.50, 3: 0.20},
            "progression_prob": 0.20
        },
        "fatigue": {
            "prevalence": 0.36,
            "tumor_importance": 0.5,
            "weight": 0.8,  # moderate
            "severity_dist": {1: 0.20, 2: 0.40, 3: 0.40},
            "duration_dist": {1: 0.40, 2: 0.35, 3: 0.25},
            "progression_prob": 0.30
        },
        "drowsiness": {
            "prevalence": 0.28,
            "tumor_importance": 0.7,
            "weight": 0.9,  # moderate
            "severity_dist": {1: 0.15, 2: 0.40, 3: 0.45},
            "duration_dist": {1: 0.15, 2: 0.25, 3: 0.60},
            "progression_prob": 0.50
        },
        "pain": {
            "prevalence": 0.156,
            "tumor_importance": 0.6,
            "weight": 0.7,  # moderate
            "severity_dist": {1: 0.10, 2: 0.40, 3: 0.50},
            "duration_dist": {1: 0.15, 2: 0.35, 3: 0.50},
            "progression_prob": 0.45
        },
        "disturbed_sleep": {
            "prevalence": 0.219,
            "tumor_importance": 0.3,
            "weight": 0.6,  # moderate
            "severity_dist": {1: 0.15, 2: 0.40, 3: 0.45},
            "duration_dist": {1: 0.40, 2: 0.40, 3: 0.20},
            "progression_prob": 0.25
        },
        "distress": {
            "prevalence": 0.214,
            "tumor_importance": 0.2,
            "weight": 0.5,  # low-moderate
            "severity_dist": {1: 0.15, 2: 0.40, 3: 0.45},
            "duration_dist": {1: 0.35, 2: 0.40, 3: 0.25},
            "progression_prob": 0.20
        },
        "sadness": {
            "prevalence": 0.159,
            "tumor_importance": 0.2,
            "weight": 0.5,  # low-moderate
            "severity_dist": {1: 0.10, 2: 0.40, 3: 0.50},
            "duration_dist": {1: 0.40, 2: 0.40, 3: 0.20},
            "progression_prob": 0.20
        },
        "irritability": {
            "prevalence": 0.169,
            "tumor_importance": 0.4,
            "weight": 0.6,  # moderate
            "severity_dist": {1: 0.10, 2: 0.40, 3: 0.50},
            "duration_dist": {1: 0.35, 2: 0.40, 3: 0.25},
            "progression_prob": 0.30
        },
        "dry_mouth": {
            "prevalence": 0.165,
            "tumor_importance": 0.1,
            "weight": 0.3,  # lowest
            "severity_dist": {1: 0.10, 2: 0.40, 3: 0.50},
            "duration_dist": {1: 0.45, 2: 0.35, 3: 0.20},
            "progression_prob": 0.15
        }
    }

    age_group_distribution = {
        "0-14": 0.039,
        "15-40": 0.143,
        "41-64": 0.418,
        "65-84": 0.35,
        "85+": 0.05
    }

    symptom_order = list(symptom_data.keys())

    def weighted_random_selection(probabilities):
        items = list(probabilities.keys())
        probs = list(probabilities.values())
        return np.random.choice(items, p=probs)

    clinical_syndromes = [
        ("seizures", "headaches", 4.4),  # Seizure+headache, PPV 4.4%
        ("headaches", "cognitive_changes", 7.2),  # Headache+cognitive, PPV 7.2%
        ("weakness", "cognitive_changes", 3.9),  # Motor+cognitive, PPV 3.9%
        ("seizures", "weakness", 1.7),
        ("memory_problems", "cognitive_changes", 1.5),
        ("balance", "weakness", 1.6),
        ("difficulty_speaking", "cognitive_changes", 1.7),
        ("headaches", "cognitive_changes", 1.6),
        ("seizures", "memory_problems", 1.5),
        ("visual_disturbances", "balance", 1.4),
        ("balance", "difficulty_speaking", 1.5)
    ]

    data = []
    for _ in range(num_samples):
        age_group = weighted_random_selection(age_group_distribution)
        if age_group == "0-14":
            age = np.random.randint(0, 15)
        elif age_group == "15-40":
            age = np.random.randint(15, 41)
        elif age_group == "41-64":
            age = np.random.randint(41, 65)
        elif age_group == "65-84":
            age = np.random.randint(65, 85)
        else:
            age = np.random.randint(85, 100)
        sex = "male" if np.random.random() < 0.5 else "female"
        patient = {
            "age": age,
            "sex": sex,
            "age_group": age_group
        }
        all_symptoms_zero = True
        severe_symptom_count = 0
        moderate_symptom_count = 0
        mild_nonprogressive_count = 0
        long_progressing_count = 0
        fatigue_cognitive_sleep_mood_count = 0
        # Track for high-risk syndrome clusters
        has_seizure = False
        has_headache = False
        has_weakness = False
        has_cognitive = False
        has_vomiting = False
        has_visual = False
        has_memory = False
        has_balance = False
        has_diff_speaking = False
        # Track for "neutral" symptoms (long+progression, new seizure, new headache, mild non-progressive)
        neutral_symptom_count = 0
        for symptom in symptom_order:
            sdata = symptom_data[symptom]
            present = np.random.random() < sdata["prevalence"]
            if present:
                severity = np.random.choice([1,2,3], p=[sdata["severity_dist"][1], sdata["severity_dist"][2], sdata["severity_dist"][3]])
                duration = np.random.choice([1,2,3], p=[sdata["duration_dist"][1], sdata["duration_dist"][2], sdata["duration_dist"][3]])
                progression = 1 if np.random.random() < sdata["progression_prob"] else 0
                patient[f"{symptom}_severity"] = severity
                patient[f"{symptom}_duration"] = duration
                patient[f"{symptom}_progression"] = progression
                all_symptoms_zero = False
                if severity == 3:
                    severe_symptom_count += 1
                elif severity == 2:
                    moderate_symptom_count += 1
                elif severity == 1 and progression == 0:
                    mild_nonprogressive_count += 1
                # Feature: long duration and progression
                if duration == 3 and progression == 1:
                    long_progressing_count += 1
                    # This symptom is "neutral" for tumor probability
                    neutral_symptom_count += 1
                # Feature: fatigue, cognitive, sleep, mood cluster
                if symptom in ["fatigue", "cognitive_changes", "disturbed_sleep", "distress", "sadness", "irritability"]:
                    if severity > 0:
                        fatigue_cognitive_sleep_mood_count += 1
                # Track for high-risk clusters
                if symptom == "seizures" and severity > 0:
                    has_seizure = True
                    # New seizure: severity=3, duration=1, progression=1
                    if severity == 3 and duration == 1 and progression == 1:
                        neutral_symptom_count += 1
                if symptom == "headaches" and severity > 0:
                    has_headache = True
                    # New headache: severity=3, duration=1, progression=1
                    if severity == 3 and duration == 1 and progression == 1:
                        neutral_symptom_count += 1
                if symptom == "weakness" and severity > 0:
                    has_weakness = True
                if symptom == "cognitive_changes" and severity > 0:
                    has_cognitive = True
                if symptom == "vomiting" and severity > 0:
                    has_vomiting = True
                if symptom == "visual_disturbances" and severity > 0:
                    has_visual = True
                if symptom == "memory_problems" and severity > 0:
                    has_memory = True
                if symptom == "balance" and severity > 0:
                    has_balance = True
                if symptom == "difficulty_speaking" and severity > 0:
                    has_diff_speaking = True
                # Mild, non-progressive symptoms are "neutral"
                if severity == 1 and progression == 0:
                    neutral_symptom_count += 1
            else:
                patient[f"{symptom}_severity"] = 0
                patient[f"{symptom}_duration"] = 0
                patient[f"{symptom}_progression"] = 0

        # --- Enhanced Tumor Presence Logic for Model Learning ---
        # High-risk syndrome clusters (from research and markdowns)
        icp_syndrome = has_headache and has_vomiting and has_visual
        cognitive_syndrome = has_cognitive and has_memory
        motor_syndrome = has_weakness and has_balance
        seizure_headache = has_seizure and has_headache
        weakness_cognitive = has_weakness and has_cognitive
        headache_cognitive = has_headache and has_cognitive
        diff_speaking_cognitive = has_diff_speaking and has_cognitive

        # --- Updated logic: "neutral" features strongly predict tumor absence unless high-risk cluster present ---
        high_risk = (
            severe_symptom_count >= 3 or
            seizure_headache or
            weakness_cognitive or
            headache_cognitive or
            diff_speaking_cognitive or
            icp_syndrome or
            cognitive_syndrome or
            motor_syndrome or
            fatigue_cognitive_sleep_mood_count >= 4
        )

        # 1. If all symptoms zero, tumor absent
        if all_symptoms_zero:
            patient["tumor_present"] = 0
        # 2. If all symptoms are mild and non-progressive, tumor absent
        elif mild_nonprogressive_count == len(symptom_order):
            patient["tumor_present"] = 0
        # 3. If high values for neutral features and NOT high-risk, tumor almost always absent
        elif (neutral_symptom_count >= 4 or mild_nonprogressive_count >= 4 or long_progressing_count >= 2) and not high_risk:
            patient["tumor_present"] = 1 if np.random.random() < 0.005 else 0 # Reduced from 0.01
        # 4. If all present symptoms are "neutral" (long+progression, new seizure, new headache, mild non-progressive), don't increase or decrease probability
        elif (neutral_symptom_count > 0 and
              severe_symptom_count == 0 and
              moderate_symptom_count == 0 and
              fatigue_cognitive_sleep_mood_count < 4 and
              not high_risk):
            patient["tumor_present"] = 1 if np.random.random() < 0.01 else 0 # Reduced from 0.02
        # 5. If fatigue, cognitive, sleep, mood cluster (>=4 of these symptoms moderate/severe), tumor likely present
        elif fatigue_cognitive_sleep_mood_count >= 4:
            patient["tumor_present"] = 1 if np.random.random() < 0.85 else 0
        # 6. High-risk clusters (strongly predictive, research-based)
        elif severe_symptom_count >= 3:
            patient["tumor_present"] = 1 if np.random.random() < 0.95 else 0
        elif seizure_headache:
            patient["tumor_present"] = 1 if np.random.random() < 0.90 else 0
        elif weakness_cognitive or headache_cognitive or diff_speaking_cognitive:
            patient["tumor_present"] = 1 if np.random.random() < 0.88 else 0
        elif icp_syndrome:
            patient["tumor_present"] = 1 if np.random.random() < 0.80 else 0
        elif cognitive_syndrome or motor_syndrome:
            patient["tumor_present"] = 1 if np.random.random() < 0.75 else 0
        elif severe_symptom_count == 2:
            patient["tumor_present"] = 1 if np.random.random() < 0.55 else 0
        elif severe_symptom_count == 1:
            patient["tumor_present"] = 1 if np.random.random() < 0.20 else 0
        elif moderate_symptom_count >= 5:
            patient["tumor_present"] = 1 if np.random.random() < 0.35 else 0
        else:
            patient["tumor_present"] = 1 if np.random.random() < 0.005 else 0 # Reduced from 0.02

        # After all symptoms are set:
        # Check for clinical syndromes
        syndrome_ppv_boost = 0
        for s1, s2, ppv in clinical_syndromes:
            if patient.get(f"{s1}_severity", 0) > 0 and patient.get(f"{s2}_severity", 0) > 0:
                syndrome_ppv_boost = max(syndrome_ppv_boost, ppv)

        # Now boost with syndrome PPV if present
        if syndrome_ppv_boost > 0 and patient["tumor_present"] == 1:
            # Add a scaled boost (tune as needed)
            patient["tumor_present"] = 1 if np.random.random() < min(1.0, 0.85 + syndrome_ppv_boost / 10) else 0

        # --- New engineered features for downstream model use ---
        patient["mild_nonprogressive_count"] = mild_nonprogressive_count
        patient["long_progressing_count"] = long_progressing_count
        patient["fatigue_cognitive_sleep_mood_count"] = fatigue_cognitive_sleep_mood_count
        patient["neutral_symptom_count"] = neutral_symptom_count

        data.append(patient)

    df = pd.DataFrame(data)
    # Balance tumor prevalence to 50/50 for model learning
    tumor_cases = df[df["tumor_present"] == 1]
    non_tumor_cases = df[df["tumor_present"] == 0]

    n_tumor = len(tumor_cases)
    n_non_tumor = len(non_tumor_cases)

    if n_tumor == 0 or n_non_tumor == 0:
        print("Warning: One class has zero samples before balancing. Outputting unbalanced data.")
        balanced_df = df
    else:
        min_samples = min(n_tumor, n_non_tumor)
        
        sampled_tumor = tumor_cases.sample(n=min_samples, random_state=42)
        sampled_non_tumor = non_tumor_cases.sample(n=min_samples, random_state=42)
        
        balanced_df = pd.concat([sampled_tumor, sampled_non_tumor])
        balanced_df = balanced_df.sample(frac=1, random_state=42).reset_index(drop=True)
        
    balanced_df.to_csv(output_file, index=False)
    print(f"Generated {len(balanced_df)} samples (tumor prevalence: {balanced_df['tumor_present'].mean():.2%})")
    print(f"Data saved to {output_file}")
    return balanced_df

if __name__ == "__main__":
    print("Generating Research-Based Brain Tumor Dataset")
    print("=" * 50)
    df = generate_research_based_synthetic_data(
        num_samples=300000, 
        output_file="brain_tumor_synthetic_data.csv"
    )
    print(f"\nDataset generation completed successfully!")
    print(f"Final dataset shape: {df.shape}")