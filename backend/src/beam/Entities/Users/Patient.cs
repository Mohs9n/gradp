using Beam.Entities.Appointments;

namespace Beam.Entities.Users;

internal class Patient : User
{
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
    public string? AllergiesDescription { get; set; }
    public string? ChronicDiseasesDescription { get; set; }
    public string EmergencyContactName { get; set; } = null!;
    public string EmergencyContactPhone { get; set; } = null!;

    // Navigation properties
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<MRIScan> MRIScans { get; set; } = [];
    public ICollection<SymptomPrediction> SymptomPredictions { get; set; } = [];
}
