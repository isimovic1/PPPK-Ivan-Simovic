using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.ConsoleApp.Domain.Enums;

namespace MedicalSystem.ConsoleApp.Domain.Entities;

public class SpecialistAppointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public int DoctorId { get; set; }

    public SpecialistAppointmentType Type { get; set; }
    public DateTime ScheduledAt { get; set; }

    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
}
