using System.Text.Json.Serialization;

namespace Beam.Application.Features.Predictions.Shared;

public static class PredictionMapperService
{
    // A dictionary to map frontend symptom names to their property prefixes in the model DTO
    // This assumes the frontend `SymptomInputDto.Name` will be consistent (e.g., "headaches", "weakness")
    // And these names directly map to the prefixes in ModelServerPredictionRequestDto
    // (e.g., "headaches" -> "HeadachesSeverity", "headaches_duration" -> "HeadachesDuration")
    // If names are different, this map needs to be more explicit.
    // For simplicity, let's assume SymptomInputDto.Name matches the snake_case prefix.
    private static readonly Dictionary<string, Action<ModelServerPredictionRequestDto, SymptomAnswersDto>> SymptomMappings =
        new Dictionary<string, Action<ModelServerPredictionRequestDto, SymptomAnswersDto>>(StringComparer.OrdinalIgnoreCase)
    {
        { "headaches", (model, ans) => { model.HeadachesSeverity = ans.Severity; model.HeadachesDuration = ans.Duration; model.HeadachesProgression = ans.Progression; } },
        { "weakness", (model, ans) => { model.WeaknessSeverity = ans.Severity; model.WeaknessDuration = ans.Duration; model.WeaknessProgression = ans.Progression; } },
        { "seizures", (model, ans) => { model.SeizuresSeverity = ans.Severity; model.SeizuresDuration = ans.Duration; model.SeizuresProgression = ans.Progression; } },
        { "vomiting", (model, ans) => { model.VomitingSeverity = ans.Severity; model.VomitingDuration = ans.Duration; model.VomitingProgression = ans.Progression; } },
        { "fatigue", (model, ans) => { model.FatigueSeverity = ans.Severity; model.FatigueDuration = ans.Duration; model.FatigueProgression = ans.Progression; } },
        { "drowsiness", (model, ans) => { model.DrowsinessSeverity = ans.Severity; model.DrowsinessDuration = ans.Duration; model.DrowsinessProgression = ans.Progression; } },
        { "memory_problems", (model, ans) => { model.MemoryProblemsSeverity = ans.Severity; model.MemoryProblemsDuration = ans.Duration; model.MemoryProblemsProgression = ans.Progression; } },
        { "cognitive_changes", (model, ans) => { model.CognitiveChangesSeverity = ans.Severity; model.CognitiveChangesDuration = ans.Duration; model.CognitiveChangesProgression = ans.Progression; } },
        { "visual_disturbances", (model, ans) => { model.VisualDisturbancesSeverity = ans.Severity; model.VisualDisturbancesDuration = ans.Duration; model.VisualDisturbancesProgression = ans.Progression; } },
        { "balance", (model, ans) => { model.BalanceSeverity = ans.Severity; model.BalanceDuration = ans.Duration; model.BalanceProgression = ans.Progression; } },
        { "disturbed_sleep", (model, ans) => { model.DisturbedSleepSeverity = ans.Severity; model.DisturbedSleepDuration = ans.Duration; model.DisturbedSleepProgression = ans.Progression; } },
        { "distress", (model, ans) => { model.DistressSeverity = ans.Severity; model.DistressDuration = ans.Duration; model.DistressProgression = ans.Progression; } },
        { "sadness", (model, ans) => { model.SadnessSeverity = ans.Severity; model.SadnessDuration = ans.Duration; model.SadnessProgression = ans.Progression; } },
        { "pain", (model, ans) => { model.PainSeverity = ans.Severity; model.PainDuration = ans.Duration; model.PainProgression = ans.Progression; } },
        { "irritability", (model, ans) => { model.IrritabilitySeverity = ans.Severity; model.IrritabilityDuration = ans.Duration; model.IrritabilityProgression = ans.Progression; } },
        { "difficulty_speaking", (model, ans) => { model.DifficultySpeakingSeverity = ans.Severity; model.DifficultySpeakingDuration = ans.Duration; model.DifficultySpeakingProgression = ans.Progression; } },
        { "dry_mouth", (model, ans) => { model.DryMouthSeverity = ans.Severity; model.DryMouthDuration = ans.Duration; model.DryMouthProgression = ans.Progression; } }
    };


    public static ModelServerPredictionRequestDto MapToModelServerRequest(FrontendPredictionRequestDto frontendRequest, DateTime birthDate, string gender)
    {
        var ageInYears = (int)((DateTime.UtcNow - birthDate).TotalDays / 365.25);
        var modelRequest = new ModelServerPredictionRequestDto
        {
            Age = ageInYears,
            Sex = gender,
            // valid values are: "0-14", "15-40", "41-64", "65-84", "85-100" 
            AgeGroup = ageInYears switch
            {
                < 15 => "0-14",
                < 41 => "15-40",
                < 65 => "41-64",
                < 85 => "65-84",
                _ => "85-100"
            }
        };

        // Initialize all symptom properties to default (None/Stable)
        // This is important if the frontend doesn't send all possible symptoms
        // The ModelServerPredictionRequestDto properties will default to 0 for enums, which is 'None' or 'Stable'.
        // So, explicit initialization might not be strictly necessary if defaults are acceptable.

        foreach (var symptomInput in frontendRequest.Symptoms)
        {
            if (symptomInput.Answers != null &&
                SymptomMappings.TryGetValue(symptomInput.Name, out var mappingAction))
            {
                mappingAction(modelRequest, symptomInput.Answers);
            }
            else
            {
                // Optional: Log or handle unknown symptom names
                Console.WriteLine($"Warning: Unknown or unmapped symptom name: {symptomInput.Name}");
            }
        }

        return modelRequest;
    }
}



public class ModelServerPredictionRequestDto
{
    [JsonPropertyName("age")]
    public int Age { get; set; }

    [JsonPropertyName("sex")]
    public string? Sex { get; set; }

    [JsonPropertyName("age_group")]
    public string? AgeGroup { get; set; }

    // --- Symptoms (flattened) ---
    [JsonPropertyName("headaches_severity")]
    public Severity HeadachesSeverity { get; set; }
    [JsonPropertyName("headaches_duration")]
    public Duration HeadachesDuration { get; set; }
    [JsonPropertyName("headaches_progression")]
    public Progression HeadachesProgression { get; set; }

    [JsonPropertyName("weakness_severity")]
    public Severity WeaknessSeverity { get; set; }
    [JsonPropertyName("weakness_duration")]
    public Duration WeaknessDuration { get; set; }
    [JsonPropertyName("weakness_progression")]
    public Progression WeaknessProgression { get; set; }

    [JsonPropertyName("seizures_severity")]
    public Severity SeizuresSeverity { get; set; }
    [JsonPropertyName("seizures_duration")]
    public Duration SeizuresDuration { get; set; }
    [JsonPropertyName("seizures_progression")]
    public Progression SeizuresProgression { get; set; }

    [JsonPropertyName("vomiting_severity")]
    public Severity VomitingSeverity { get; set; }
    [JsonPropertyName("vomiting_duration")]
    public Duration VomitingDuration { get; set; }
    [JsonPropertyName("vomiting_progression")]
    public Progression VomitingProgression { get; set; }

    [JsonPropertyName("fatigue_severity")]
    public Severity FatigueSeverity { get; set; }
    [JsonPropertyName("fatigue_duration")]
    public Duration FatigueDuration { get; set; }
    [JsonPropertyName("fatigue_progression")]
    public Progression FatigueProgression { get; set; }

    [JsonPropertyName("drowsiness_severity")]
    public Severity DrowsinessSeverity { get; set; }
    [JsonPropertyName("drowsiness_duration")]
    public Duration DrowsinessDuration { get; set; }
    [JsonPropertyName("drowsiness_progression")]
    public Progression DrowsinessProgression { get; set; }

    [JsonPropertyName("memory_problems_severity")]
    public Severity MemoryProblemsSeverity { get; set; }
    [JsonPropertyName("memory_problems_duration")]
    public Duration MemoryProblemsDuration { get; set; }
    [JsonPropertyName("memory_problems_progression")]
    public Progression MemoryProblemsProgression { get; set; }

    [JsonPropertyName("cognitive_changes_severity")]
    public Severity CognitiveChangesSeverity { get; set; }
    [JsonPropertyName("cognitive_changes_duration")]
    public Duration CognitiveChangesDuration { get; set; }
    [JsonPropertyName("cognitive_changes_progression")]
    public Progression CognitiveChangesProgression { get; set; }

    [JsonPropertyName("visual_disturbances_severity")]
    public Severity VisualDisturbancesSeverity { get; set; }
    [JsonPropertyName("visual_disturbances_duration")]
    public Duration VisualDisturbancesDuration { get; set; }
    [JsonPropertyName("visual_disturbances_progression")]
    public Progression VisualDisturbancesProgression { get; set; }

    [JsonPropertyName("balance_severity")]
    public Severity BalanceSeverity { get; set; }
    [JsonPropertyName("balance_duration")]
    public Duration BalanceDuration { get; set; }
    [JsonPropertyName("balance_progression")]
    public Progression BalanceProgression { get; set; }

    [JsonPropertyName("disturbed_sleep_severity")]
    public Severity DisturbedSleepSeverity { get; set; }
    [JsonPropertyName("disturbed_sleep_duration")]
    public Duration DisturbedSleepDuration { get; set; }
    [JsonPropertyName("disturbed_sleep_progression")]
    public Progression DisturbedSleepProgression { get; set; }

    [JsonPropertyName("distress_severity")]
    public Severity DistressSeverity { get; set; }
    [JsonPropertyName("distress_duration")]
    public Duration DistressDuration { get; set; }
    [JsonPropertyName("distress_progression")]
    public Progression DistressProgression { get; set; }

    [JsonPropertyName("sadness_severity")]
    public Severity SadnessSeverity { get; set; }
    [JsonPropertyName("sadness_duration")]
    public Duration SadnessDuration { get; set; }
    [JsonPropertyName("sadness_progression")]
    public Progression SadnessProgression { get; set; }

    [JsonPropertyName("pain_severity")]
    public Severity PainSeverity { get; set; }
    [JsonPropertyName("pain_duration")]
    public Duration PainDuration { get; set; }
    [JsonPropertyName("pain_progression")]
    public Progression PainProgression { get; set; }

    [JsonPropertyName("irritability_severity")]
    public Severity IrritabilitySeverity { get; set; }
    [JsonPropertyName("irritability_duration")]
    public Duration IrritabilityDuration { get; set; }
    [JsonPropertyName("irritability_progression")]
    public Progression IrritabilityProgression { get; set; }

    [JsonPropertyName("difficulty_speaking_severity")]
    public Severity DifficultySpeakingSeverity { get; set; }
    [JsonPropertyName("difficulty_speaking_duration")]
    public Duration DifficultySpeakingDuration { get; set; }
    [JsonPropertyName("difficulty_speaking_progression")]
    public Progression DifficultySpeakingProgression { get; set; }

    [JsonPropertyName("dry_mouth_severity")]
    public Severity DryMouthSeverity { get; set; }
    [JsonPropertyName("dry_mouth_duration")]
    public Duration DryMouthDuration { get; set; }
    [JsonPropertyName("dry_mouth_progression")]
    public Progression DryMouthProgression { get; set; }
}
