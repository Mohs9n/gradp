using Beam.Entities.Appointments;

namespace Beam.Entities.Users;

internal class Doctor : User
{
    public string NationalId { get; set; } = null!;
    public string PictureUrl { get; set; } = null!;
    public string HospitalName { get; set; } = null!;
    public string LocationDescription { get; set; } = null!;
    public TimeSpan WorkStart { get; set; }
    public TimeSpan WorkEnd { get; set; }

    // Added properties
    public string Specialization { get; set; } = null!;
    public string Qualifications { get; set; } = null!;
    public int YearsOfExperience { get; set; }
    public bool IsApproved { get; set; } = false; 
    public decimal ConsultationFee { get; set; }
    public string Biography { get; set; } = null!;

    // Navigation properties
    public ICollection<Appointment> Appointments { get; set; } = [];
}
