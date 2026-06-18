using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalSystem.ConsoleApp.Domain.Entities;

public class PatientCondition
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public int ConditionId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public Patient Patient { get; set; } = null!;
    public Condition Condition { get; set; } = null!;
}

