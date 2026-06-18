using MedicalSystem.Console.Domain.Enums;
using MedicalSystem.ConsoleApp.Domain.Enums;

namespace MedicalSystem.ConsoleApp.Domain.Entities;

public class Patient
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public string Oib { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }

    public string ResidenceAddress { get; set; } = null!;
    public string DomicileAddress { get; set; } = null!;

    public ICollection<PatientCondition> Conditions { get; set; } = new List<PatientCondition>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public ICollection<SpecialistAppointment> Appointments { get; set; } = new List<SpecialistAppointment>();
}
