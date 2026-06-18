using MedicalSystem.Console.Domain.Enums;
using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using MedicalSystem.ConsoleApp.Domain.Enums;
using MedicalSystem.ConsoleApp.Services;

namespace MedicalSystem.ConsoleApp.Services;

public class ConsoleMenu
{
    private readonly PatientService _patients;
    private readonly ConditionService _conditions;
    private readonly MedicationService _medications;
    private readonly PrescriptionService _prescriptions;
    private readonly SpecialistAppointmentService _appointments;
    private readonly PatientConditionService _patientConditions;

    public ConsoleMenu(MedicalContext db)
    {
        _patients = new PatientService(db);
        _conditions = new ConditionService(db);
        _medications = new MedicationService(db);
        _prescriptions = new PrescriptionService(db);
        _appointments = new SpecialistAppointmentService(db);
        _patientConditions = new PatientConditionService(db);
    }

    public async Task RunAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== MedicalSystem (EF Core + PostgreSQL) ===");
            System.Console.WriteLine("1) Patients (CRUD)");
            System.Console.WriteLine("2) Conditions (CRUD)");
            System.Console.WriteLine("3) Patient Conditions (CRUD - illness history)");
            System.Console.WriteLine("4) Medications (CRUD)");
            System.Console.WriteLine("5) Prescriptions (CRUD)");
            System.Console.WriteLine("6) Appointments (CRUD)");
            System.Console.WriteLine("0) Exit");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await PatientsMenuAsync(); break;
                case "2": await ConditionsMenuAsync(); break;
                case "3": await PatientConditionsMenuAsync(); break;
                case "4": await MedicationsMenuAsync(); break;
                case "5": await PrescriptionsMenuAsync(); break;
                case "6": await AppointmentsMenuAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }
//Pacijenti
    private async Task PatientsMenuAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Patients ===");
            System.Console.WriteLine("1) List");
            System.Console.WriteLine("2) Create");
            System.Console.WriteLine("3) Update");
            System.Console.WriteLine("4) Delete");
            System.Console.WriteLine("0) Back");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await ListPatientsAsync(); break;
                case "2": await CreatePatientAsync(); break;
                case "3": await UpdatePatientAsync(); break;
                case "4": await DeletePatientAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    private async Task ListPatientsAsync()
    {
        var list = await _patients.GetAllAsync();

        System.Console.Clear();
        System.Console.WriteLine("=== Patients (List) ===");

        if (list.Count == 0) { Pause("No patients found."); return; }

        foreach (var p in list)
            System.Console.WriteLine($"{p.Id}: {p.FirstName} {p.LastName}, OIB={p.Oib}, DOB={p.DateOfBirth:yyyy-MM-dd}, Gender={p.Gender}");

        Pause("Done.");
    }

    private async Task CreatePatientAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Patients (Create) ===");

        var p = new Patient
        {
            FirstName = ReadRequired("First name: "),
            LastName = ReadRequired("Last name: "),
            Oib = ReadOib("OIB (unique): "),
            DateOfBirth = ReadDate("Date of birth (yyyy-MM-dd): "),
            Gender = ReadGender(),
            ResidenceAddress = ReadRequired("Residence address: "),
            DomicileAddress = ReadRequired("Domicile address: ")
        };

        var ok = await _patients.CreateAsync(p);

        Pause(ok
           ? $"Created patient with Id={p.Id}."
           : $"Create failed: {_patients.LastError ?? "Unknown database error."}");

    }

    private async Task UpdatePatientAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Patients (Update) ===");

        var id = ReadInt("Patient Id: ");
        var p = await _patients.GetByIdAsync(id);

        if (p == null) { Pause("Patient not found."); return; }

        System.Console.WriteLine("Press ENTER to keep existing value.");

        p.FirstName = ReadOptional("First name", p.FirstName);
        p.LastName = ReadOptional("Last name", p.LastName);
        p.Oib = ReadOptional("OIB (unique)", p.Oib);
        if (p.Oib.Length != 11 || !p.Oib.All(char.IsDigit))
        {
            Pause("OIB must be exactly 11 digits.");
            return;
        }
        p.DateOfBirth = ReadOptionalDate("Date of birth (yyyy-MM-dd)", p.DateOfBirth);
        p.Gender = ReadOptionalGender(p.Gender);
        p.ResidenceAddress = ReadOptional("Residence address", p.ResidenceAddress);
        p.DomicileAddress = ReadOptional("Domicile address", p.DomicileAddress);

        var ok = await _patients.UpdateAsync(p);

        Pause(ok ? "Updated." : $"Update failed: {_patients.LastError ?? "Unknown database error."}");

    }

    private async Task DeletePatientAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Patients (Delete) ===");

        var id = ReadInt("Patient Id: ");
        var ok = await _patients.DeleteAsync(id);

        Pause(ok ? "Deleted." : "Patient not found.");
    }

//conditions.
    private async Task ConditionsMenuAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Conditions ===");
            System.Console.WriteLine("1) List");
            System.Console.WriteLine("2) Create");
            System.Console.WriteLine("3) Update");
            System.Console.WriteLine("4) Delete");
            System.Console.WriteLine("0) Back");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await ListConditionsAsync(); break;
                case "2": await CreateConditionAsync(); break;
                case "3": await UpdateConditionAsync(); break;
                case "4": await DeleteConditionAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    private async Task ListConditionsAsync()
    {
        var list = await _conditions.GetAllAsync();

        System.Console.Clear();
        System.Console.WriteLine("=== Conditions (List) ===");

        if (list.Count == 0) { Pause("No conditions found."); return; }

        foreach (var c in list)
            System.Console.WriteLine($"{c.Id}: {c.Name}");

        Pause("Done.");
    }

    private async Task CreateConditionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Conditions (Create) ===");

        var c = new Condition { Name = ReadRequired("Name (unique): ") };
        var ok = await _conditions.CreateAsync(c);

        Pause(ok
         ? $"Created condition with Id={c.Id}."
         : $"Create failed: {_conditions.LastError ?? "Unknown database error."}");

    }

    private async Task UpdateConditionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Conditions (Update) ===");

        var id = ReadInt("Condition Id: ");
        var c = await _conditions.GetByIdAsync(id);
        if (c == null) { Pause("Condition not found."); return; }

        System.Console.WriteLine("Press ENTER to keep existing value.");
        c.Name = ReadOptional("Name (unique)", c.Name);

        var ok = await _conditions.UpdateAsync(c);
        Pause(ok ? "Updated." : $"Update failed: {_conditions.LastError ?? "Unknown database error."}");

    }

    private async Task DeleteConditionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Conditions (Delete) ===");

        var id = ReadInt("Condition Id: ");
        var ok = await _conditions.DeleteAsync(id);

        Pause(ok ? "Deleted." : $"Delete failed: {_conditions.LastError ?? "Unknown database error."}");

    }
//pacijenti+konditions
    private async Task PatientConditionsMenuAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Patient Conditions (Illness History) ===");
            System.Console.WriteLine("1) List");
            System.Console.WriteLine("2) Create (assign condition to patient)");
            System.Console.WriteLine("3) Update (change dates)");
            System.Console.WriteLine("4) Delete");
            System.Console.WriteLine("0) Back");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await ListPatientConditionsAsync(); break;
                case "2": await CreatePatientConditionAsync(); break;
                case "3": await UpdatePatientConditionAsync(); break;
                case "4": await DeletePatientConditionAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    private async Task ListPatientConditionsAsync()
    {
        var list = await _patientConditions.GetAllAsync();

        System.Console.Clear();
        System.Console.WriteLine("=== Patient Conditions (List) ===");

        if (list.Count == 0) { Pause("No patient conditions found."); return; }

        foreach (var pc in list)
        {
            var patientName = pc.Patient != null ? $"{pc.Patient.FirstName} {pc.Patient.LastName}" : $"PatientId={pc.PatientId}";
            var conditionName = pc.Condition != null ? pc.Condition.Name : $"ConditionId={pc.ConditionId}";
            var end = pc.EndDate.HasValue ? pc.EndDate.Value.ToString("yyyy-MM-dd") : "NULL";

            System.Console.WriteLine($"{pc.Id}: {patientName} -> {conditionName} | Start={pc.StartDate:yyyy-MM-dd} | End={end}");
        }

        Pause("Done.");
    }

    private async Task CreatePatientConditionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Patient Condition (Create) ===");

        var pc = new PatientCondition
        {
            PatientId = ReadInt("Patient Id: "),
            ConditionId = ReadInt("Condition Id: "),
            StartDate = ReadDate("Start date (yyyy-MM-dd): "),
            EndDate = ReadNullableDate("End date (yyyy-MM-dd) or ENTER for NULL: ")
        };

        var ok = await _patientConditions.CreateAsync(pc);
        Pause(ok
           ? $"Created patient-condition Id={pc.Id}."
              : $"Create failed: {_patientConditions.LastError ?? "Unknown database error."}");

    }

    private async Task UpdatePatientConditionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Patient Condition (Update) ===");

        var id = ReadInt("PatientCondition Id: ");
        var pc = await _patientConditions.GetByIdAsync(id);
        if (pc == null) { Pause("Not found."); return; }

        System.Console.WriteLine("Press ENTER to keep existing value.");

        pc.StartDate = ReadOptionalDate("Start date (yyyy-MM-dd)", pc.StartDate);
        pc.EndDate = ReadOptionalNullableDate("End date (yyyy-MM-dd) or ENTER for NULL", pc.EndDate);

        var ok = await _patientConditions.UpdateAsync(pc);
        Pause(ok ? "Updated." : $"Update failed: {_patientConditions.LastError ?? "Unknown database error."}");

    }

    private async Task DeletePatientConditionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Patient Condition (Delete) ===");

        var id = ReadInt("PatientCondition Id: ");
        var ok = await _patientConditions.DeleteAsync(id);

        Pause(ok ? "Deleted." : $"Delete failed: {_patientConditions.LastError ?? "Unknown database error."}");

    }

  //medikamenti
    private async Task MedicationsMenuAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Medications ===");
            System.Console.WriteLine("1) List");
            System.Console.WriteLine("2) Create");
            System.Console.WriteLine("3) Update");
            System.Console.WriteLine("4) Delete");
            System.Console.WriteLine("0) Back");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await ListMedicationsAsync(); break;
                case "2": await CreateMedicationAsync(); break;
                case "3": await UpdateMedicationAsync(); break;
                case "4": await DeleteMedicationAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    private async Task ListMedicationsAsync()
    {
        var list = await _medications.GetAllAsync();
        System.Console.Clear();
        System.Console.WriteLine("=== Medications (List) ===");

        if (list.Count == 0) { Pause("No medications found."); return; }

        foreach (var m in list)
            System.Console.WriteLine($"{m.Id}: {m.Name}");

        Pause("Done.");
    }

    private async Task CreateMedicationAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Medications (Create) ===");

        var m = new Medication { Name = ReadRequired("Name (unique): ") };
        var ok = await _medications.CreateAsync(m);

        Pause(ok
          ? $"Created medication with Id={m.Id}."
         : $"Create failed: {_medications.LastError ?? "Unknown database error."}");

    }

    private async Task UpdateMedicationAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Medications (Update) ===");

        var id = ReadInt("Medication Id: ");
        var m = await _medications.GetByIdAsync(id);
        if (m == null) { Pause("Medication not found."); return; }

        System.Console.WriteLine("Press ENTER to keep existing value.");
        m.Name = ReadOptional("Name (unique)", m.Name);

        var ok = await _medications.UpdateAsync(m);
        Pause(ok ? "Updated." : $"Update failed: {_medications.LastError ?? "Unknown database error."}");

    }

    private async Task DeleteMedicationAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Medications (Delete) ===");

        var id = ReadInt("Medication Id: ");
        var ok = await _medications.DeleteAsync(id);

        Pause(ok ? "Deleted." : $"Delete failed: {_medications.LastError ?? "Unknown database error."}");

    }

//recepti
    private async Task PrescriptionsMenuAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Prescriptions ===");
            System.Console.WriteLine("1) List");
            System.Console.WriteLine("2) Create");
            System.Console.WriteLine("3) Update");
            System.Console.WriteLine("4) Delete");
            System.Console.WriteLine("0) Back");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await ListPrescriptionsAsync(); break;
                case "2": await CreatePrescriptionAsync(); break;
                case "3": await UpdatePrescriptionAsync(); break;
                case "4": await DeletePrescriptionAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    private async Task ListPrescriptionsAsync()
    {
        var list = await _prescriptions.GetAllAsync();
        System.Console.Clear();
        System.Console.WriteLine("=== Prescriptions (List) ===");

        if (list.Count == 0) { Pause("No prescriptions found."); return; }

        foreach (var pr in list)
        {
            System.Console.WriteLine(
                $"{pr.Id}: PatientId={pr.PatientId}, ConditionId={pr.ConditionId}, MedicationId={pr.MedicationId}, " +
                $"Dose={pr.DoseAmount} {pr.DoseUnit}, Freq={pr.Frequency}, Start={pr.StartDate:yyyy-MM-dd}, End={(pr.EndDate.HasValue ? pr.EndDate.Value.ToString("yyyy-MM-dd") : "NULL")}"
            );
        }

        Pause("Done.");
    }

    private async Task CreatePrescriptionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Prescriptions (Create) ===");

        var pr = new Prescription
        {
            PatientId = ReadInt("Patient Id: "),
            ConditionId = ReadInt("Condition Id: "),
            MedicationId = ReadInt("Medication Id: "),
            DoseAmount = ReadDecimal("Dose amount (decimal): "),
            DoseUnit = ReadRequired("Dose unit (e.g., mg, tablets): "),
            Frequency = ReadRequired("Frequency (e.g., 3 puta dnevno): "),
            StartDate = ReadDate("Start date (yyyy-MM-dd): "),
            EndDate = ReadNullableDate("End date (yyyy-MM-dd) or ENTER for NULL: ")
        };

        var ok = await _prescriptions.CreateAsync(pr);
        Pause(ok
          ? $"Created prescription with Id={pr.Id}."
          : $"Create failed: {_prescriptions.LastError ?? "Unknown database error."}");

    }

    private async Task UpdatePrescriptionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Prescriptions (Update) ===");

        var id = ReadInt("Prescription Id: ");
        var pr = await _prescriptions.GetByIdAsync(id);
        if (pr == null) { Pause("Prescription not found."); return; }

        System.Console.WriteLine("Press ENTER to keep existing value.");

        pr.DoseAmount = ReadOptionalDecimal("Dose amount", pr.DoseAmount);
        pr.DoseUnit = ReadOptional("Dose unit", pr.DoseUnit);
        pr.Frequency = ReadOptional("Frequency", pr.Frequency);
        pr.StartDate = ReadOptionalDate("Start date (yyyy-MM-dd)", pr.StartDate);
        pr.EndDate = ReadOptionalNullableDate("End date (yyyy-MM-dd) or ENTER for NULL", pr.EndDate);

        var ok = await _prescriptions.UpdateAsync(pr);
        Pause(ok ? "Updated." : $"Update failed: {_prescriptions.LastError ?? "Unknown database error."}");

    }

    private async Task DeletePrescriptionAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Prescriptions (Delete) ===");

        var id = ReadInt("Prescription Id: ");
        var ok = await _prescriptions.DeleteAsync(id);

        Pause(ok ? "Deleted." : $"Delete failed: {_prescriptions.LastError ?? "Unknown database error."}");

    }

   //appointments
    private async Task AppointmentsMenuAsync()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== Appointments ===");
            System.Console.WriteLine("1) List");
            System.Console.WriteLine("2) Create");
            System.Console.WriteLine("3) Update");
            System.Console.WriteLine("4) Delete");
            System.Console.WriteLine("0) Back");
            System.Console.Write("Choice: ");

            var choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": await ListAppointmentsAsync(); break;
                case "2": await CreateAppointmentAsync(); break;
                case "3": await UpdateAppointmentAsync(); break;
                case "4": await DeleteAppointmentAsync(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    private async Task ListAppointmentsAsync()
    {
        var list = await _appointments.GetAllAsync();

        System.Console.Clear();
        System.Console.WriteLine("=== Appointments (List) ===");

        if (list.Count == 0) { Pause("No appointments found."); return; }

        foreach (var a in list)
            System.Console.WriteLine($"{a.Id}: PatientId={a.PatientId}, DoctorId={a.DoctorId}, Type={a.Type}, ScheduledAt={a.ScheduledAt:yyyy-MM-dd HH:mm}");

        Pause("Done.");
    }

    private async Task CreateAppointmentAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Appointments (Create) ===");

        var a = new SpecialistAppointment
        {
            PatientId = ReadInt("Patient Id: "),
            DoctorId = ReadInt("Doctor Id: "),
            Type = ReadAppointmentType(),
            ScheduledAt = ReadDateTime("Scheduled at (yyyy-MM-dd HH:mm): ")
        };

        var ok = await _appointments.CreateAsync(a);
        Pause(ok
         ? $"Created appointment with Id={a.Id}."
         : $"Create failed: {_appointments.LastError ?? "Unknown database error."}");

    }

    private async Task UpdateAppointmentAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Appointments (Update) ===");

        var id = ReadInt("Appointment Id: ");
        var a = await _appointments.GetByIdAsync(id);
        if (a == null) { Pause("Appointment not found."); return; }

        System.Console.WriteLine("Press ENTER to keep existing value.");
        a.ScheduledAt = ReadOptionalDateTime("Scheduled at (yyyy-MM-dd HH:mm)", a.ScheduledAt);
        a.Type = ReadOptionalAppointmentType(a.Type);

        var ok = await _appointments.UpdateAsync(a);
        Pause(ok ? "Updated." : $"Update failed: {_appointments.LastError ?? "Unknown database error."}");

    }

    private async Task DeleteAppointmentAsync()
    {
        System.Console.Clear();
        System.Console.WriteLine("=== Appointments (Delete) ===");

        var id = ReadInt("Appointment Id: ");
        var ok = await _appointments.DeleteAsync(id);

        Pause(ok ? "Deleted." : $"Delete failed: {_appointments.LastError ?? "Unknown database error."}");

    }

//helperi
    private static void Pause(string message)
    {
        System.Console.WriteLine();
        System.Console.WriteLine(message);
        System.Console.WriteLine("Press ENTER to continue...");
        System.Console.ReadLine();
    }

    private static string ReadRequired(string label)
    {
        while (true)
        {
            System.Console.Write(label);
            var s = System.Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(s)) return s;
            System.Console.WriteLine("Value is required.");
        }
    }

    private static string ReadOib(string label)
    {
        while (true)
        {
            System.Console.Write(label);
            var s = System.Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(s))
            {
                System.Console.WriteLine("OIB is required.");
                continue;
            }

            if (s.Length != 11 || !s.All(char.IsDigit))
            {
                System.Console.WriteLine("OIB must be exactly 11 digits.");
                continue;
            }

            return s;
        }
    }


    private static int ReadInt(string label)
    {
        while (true)
        {
            System.Console.Write(label);
            var s = System.Console.ReadLine();
            if (int.TryParse(s, out var val) && val > 0) return val;
            System.Console.WriteLine("Enter a valid positive integer.");
        }
    }

    private static decimal ReadDecimal(string label)
    {
        while (true)
        {
            System.Console.Write(label);
            var s = System.Console.ReadLine();
            if (decimal.TryParse(s, out var val)) return val;
            System.Console.WriteLine("Enter a valid decimal number.");
        }
    }

    private static decimal ReadOptionalDecimal(string label, decimal current)
    {
        System.Console.Write($"{label} [{current}]: ");
        var s = System.Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(s)) return current;
        return decimal.TryParse(s, out var val) ? val : current;
    }


    private static DateTime ReadDate(string label)
    {
        while (true)
        {
            System.Console.Write(label);
            var s = System.Console.ReadLine();
            if (DateTime.TryParse(s, out var dt))
                return DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

            System.Console.WriteLine("Invalid date. Example: 2001-12-31");
        }
    }



    private static DateTime? ReadNullableDate(string label)
    {
        System.Console.Write(label);
        var s = System.Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(s)) return null;

        if (DateTime.TryParse(s, out var dt))
            return DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

        return null;
    }

    private static DateTime ReadOptionalDate(string label, DateTime current)
    {
        System.Console.Write($"{label} [{current:yyyy-MM-dd}]: ");
        var s = System.Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(s)) return current;

        if (DateTime.TryParse(s, out var dt))
            return DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

        return current;
    }



    private static DateTime? ReadOptionalNullableDate(string label, DateTime? current)
    {
        var currentText = current.HasValue ? current.Value.ToString("yyyy-MM-dd") : "NULL";
        System.Console.Write($"{label} [{currentText}]: ");
        var s = System.Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(s)) return current;
        if (s.Equals("null", StringComparison.OrdinalIgnoreCase)) return null;

        if (DateTime.TryParse(s, out var dt))
            return DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

        return current;
    }




    private static DateTime ReadDateTime(string label)
    {
        while (true)
        {
            System.Console.Write(label);
            var s = System.Console.ReadLine();

            if (DateTime.TryParse(s, out var dt))
                return DateTime.SpecifyKind(dt, DateTimeKind.Utc);

            System.Console.WriteLine("Invalid datetime. Example: 2026-02-08 19:30");
        }
    }


    private static DateTime ReadOptionalDateTime(string label, DateTime current)
    {
        System.Console.Write($"{label} [{current:yyyy-MM-dd HH:mm}]: ");
        var s = System.Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(s)) return current;

        if (DateTime.TryParse(s, out var dt))
            return DateTime.SpecifyKind(dt, DateTimeKind.Utc);

        return current;
    }


    private static string ReadOptional(string label, string current)
    {
        System.Console.Write($"{label} [{current}]: ");
        var s = System.Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(s) ? current : s;
    }

    private static Gender ReadGender()
    {
        while (true)
        {
            System.Console.Write("Gender (1=Male, 2=Female): ");
            var s = System.Console.ReadLine();
            if (s == "1") return Gender.Male;
            if (s == "2") return Gender.Female;
            System.Console.WriteLine("Invalid. Enter 1 or 2.");
        }
    }

    private static Gender ReadOptionalGender(Gender current)
    {
        System.Console.Write($"Gender (1=Male, 2=Female) [{(int)current}={current}]: ");
        var s = System.Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(s)) return current;
        if (s == "1") return Gender.Male;
        if (s == "2") return Gender.Female;
        return current;
    }

    //private static SpecialistAppointmentType ReadAppointmentType()      ////////NEVALJA PROLAZI I 123 /kod create ui updajte
    //{
    //    while (true)
    //    {
    //        System.Console.Write("Type (CT/MR/ULTRA/EKG/ECHO/OKO/DERM/DENTA/MAMMO/EEG): ");
    //        var s = System.Console.ReadLine()?.Trim();
    //        if (Enum.TryParse<SpecialistAppointmentType>(s, true, out var t)) return t;
    //        System.Console.WriteLine("Invalid type.");
    //    }
    //}

    private static SpecialistAppointmentType ReadAppointmentType()
    {
        while (true)
        {
            System.Console.Write("Type (CT/MR/ULTRA/EKG/ECHO/OKO/DERM/DENTA/MAMMO/EEG): ");
            var s = System.Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(s))
            {
                System.Console.WriteLine("Invalid type.");
                continue;
            }

            // Nesmje bit digit!!"!
            if (s.All(char.IsDigit))
            {
                System.Console.WriteLine("Invalid type. Use a code like CT, MR, ULTRA, etc.");
                continue;
            }

            if (Enum.TryParse<SpecialistAppointmentType>(s, true, out var t))
                return t;

            System.Console.WriteLine("Invalid type.");
        }
    }

    private static SpecialistAppointmentType ReadOptionalAppointmentType(SpecialistAppointmentType current)
    {
        System.Console.Write($"Type [{current}]: ");
        var s = System.Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(s)) return current;

        if (s.All(char.IsDigit))
        {
            System.Console.WriteLine("Invalid type. Use a code like CT, MR, ULTRA, etc.");
            return current;
        }

        return Enum.TryParse<SpecialistAppointmentType>(s, true, out var t) ? t : current;
    }



    //private static SpecialistAppointmentType ReadOptionalAppointmentType(SpecialistAppointmentType current)
    //{
    //    System.Console.Write($"Type [{current}]: ");
    //    var s = System.Console.ReadLine()?.Trim();
    //    if (string.IsNullOrWhiteSpace(s)) return current;
    //    return Enum.TryParse<SpecialistAppointmentType>(s, true, out var t) ? t : current;
    //}
}
