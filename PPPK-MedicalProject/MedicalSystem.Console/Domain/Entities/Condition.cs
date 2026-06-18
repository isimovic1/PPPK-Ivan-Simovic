using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalSystem.ConsoleApp.Domain.Entities;

public class Condition
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<PatientCondition> PatientConditions { get; set; } = new List<PatientCondition>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
