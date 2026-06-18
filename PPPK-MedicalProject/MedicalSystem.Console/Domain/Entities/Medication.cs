using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalSystem.ConsoleApp.Domain.Entities;

public class Medication
{
    public int Id { get; set; }

    public string Name { get; set; } = null!; 

    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
