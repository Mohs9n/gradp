using System.Text.Json.Serialization;

namespace Beam.Entities.Appointments;

internal class MRIScan
{
    public int Id { get; set; }
    public string PatientId { get; set; } = null!;
    public string ScanPictureUrl { get; set; } = null!;
    public DateTime ScanTime { get; set; }
    public MRIPredictionResult ModelResult { get; set; } = null!;
}


internal class MRIPredictionResult
{
    [JsonPropertyName("presence_prediction")]
    public PredictionResult Presence { get; set; } = null!;

    [JsonPropertyName("class_prediction")]
    public PredictionResult? Class { get; set; }
}

internal class PredictionResult
{
    [JsonPropertyName("prediction")]
    public string Prediction { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public float Confidence { get; set; }
}
