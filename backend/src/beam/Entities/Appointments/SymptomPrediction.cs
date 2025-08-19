using Beam.Application.Features.Predictions;

namespace Beam.Entities.Appointments;

public class SymptomPrediction
{
    public int Id { get; set; }
    public string PatientId { get; set; } = null!;
    public FrontendPredictionRequestDto UserRequest { get; set; } = null!;
    public SymptomsModelResponse ModelResult { get; set; } = null!; 
    public DateTime CreatedAt { get; set; }
}
