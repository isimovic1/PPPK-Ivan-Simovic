using MedicalSystem.Console.Domain.Enums;
using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using MedicalSystem.ConsoleApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MedicalSystem.ConsoleApp.Services;

public static class Seeder
{
    public static async Task SeedDoctorsIfEmptyAsync(MedicalContext db)
    {
        if (await db.Doctors.AnyAsync())
            return;

        var doctors = new List<Doctor>
        {
            new() { FirstName = "Ana", LastName = "Kovac", Specialization = "Radiology" },
            new() { FirstName = "Marko", LastName = "Horvat", Specialization = "Cardiology" },
            new() { FirstName = "Ivana", LastName = "Novak", Specialization = "Dermatology" },
            new() { FirstName = "Petar", LastName = "Babic", Specialization = "Dentistry" },
            new() { FirstName = "Maja", LastName = "Juric", Specialization = "Ophthalmology" },
            new() { FirstName = "Luka", LastName = "Maric", Specialization = "Neurology" }
        };

        db.Doctors.AddRange(doctors);
        await db.SaveChangesAsync();
    }

    public static async Task SeedDemoDataIfEmptyAsync(MedicalContext db)
    {
        await SeedDoctorsIfEmptyAsync(db);

        if (await db.Conditions.AnyAsync())
            return;

        System.Console.WriteLine("Seeding demo data...");

        var existingOibs = await db.Patients.Select(p => p.Oib).ToListAsync();

        var demoPatients = new List<Patient>
        {
            new()
            {
                FirstName = "Ivan",
                LastName = "Horvat",
                Oib = "12345678901",
                DateOfBirth = new DateTime(1985, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                Gender = Gender.Male,
                ResidenceAddress = "Ilica 45, Zagreb",
                DomicileAddress = "Vukovarska 12, Osijek"
            },
            new()
            {
                FirstName = "Maja",
                LastName = "Novak",
                Oib = "23456789012",
                DateOfBirth = new DateTime(1992, 7, 22, 0, 0, 0, DateTimeKind.Utc),
                Gender = Gender.Female,
                ResidenceAddress = "Obala 8, Split",
                DomicileAddress = "Obala 8, Split"
            },
            new()
            {
                FirstName = "Petar",
                LastName = "Kovacic",
                Oib = "34567890123",
                DateOfBirth = new DateTime(1978, 11, 3, 0, 0, 0, DateTimeKind.Utc),
                Gender = Gender.Male,
                ResidenceAddress = "Riva 3, Rijeka",
                DomicileAddress = "Gajeva 19, Rijeka"
            }
        };

        foreach (var patient in demoPatients.Where(p => !existingOibs.Contains(p.Oib)))
            db.Patients.Add(patient);

        var conditions = new List<Condition>
        {
            new() { Name = "Hipertension" },
            new() { Name = "Diabetes mellitus tip 2" },
            new() { Name = "Astma" },
            new() { Name = "Alergijski rinitis" }
        };

        var medications = new List<Medication>
        {
            new() { Name = "Enalapril" },
            new() { Name = "Metformin" },
            new() { Name = "Salbutamol inhaler" },
            new() { Name = "Cetirizin" }
        };

        db.Conditions.AddRange(conditions);
        db.Medications.AddRange(medications);
        await db.SaveChangesAsync();

        var patients = await db.Patients.OrderBy(p => p.Id).Take(3).ToListAsync();
        if (patients.Count == 0)
        {
            System.Console.WriteLine("No patients available for demo relations.");
            return;
        }

        var doctors = await db.Doctors.OrderBy(d => d.Id).ToListAsync();
        var p0 = patients[0];
        var p1 = patients.Count > 1 ? patients[1] : patients[0];
        var p2 = patients.Count > 2 ? patients[2] : patients[0];

        db.PatientConditions.AddRange(
            new PatientCondition
            {
                PatientId = p0.Id,
                ConditionId = conditions[0].Id,
                StartDate = new DateTime(2020, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new PatientCondition
            {
                PatientId = p0.Id,
                ConditionId = conditions[1].Id,
                StartDate = new DateTime(2021, 6, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new PatientCondition
            {
                PatientId = p1.Id,
                ConditionId = conditions[2].Id,
                StartDate = new DateTime(2019, 4, 20, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2023, 9, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new PatientCondition
            {
                PatientId = p2.Id,
                ConditionId = conditions[3].Id,
                StartDate = new DateTime(2022, 2, 14, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        db.Prescriptions.AddRange(
            new Prescription
            {
                PatientId = p0.Id,
                ConditionId = conditions[0].Id,
                MedicationId = medications[0].Id,
                DoseAmount = 10,
                DoseUnit = "mg",
                Frequency = "1 put dnevno",
                StartDate = new DateTime(2020, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new Prescription
            {
                PatientId = p0.Id,
                ConditionId = conditions[1].Id,
                MedicationId = medications[1].Id,
                DoseAmount = 500,
                DoseUnit = "mg",
                Frequency = "2 puta dnevno",
                StartDate = new DateTime(2021, 6, 5, 0, 0, 0, DateTimeKind.Utc)
            },
            new Prescription
            {
                PatientId = p1.Id,
                ConditionId = conditions[2].Id,
                MedicationId = medications[2].Id,
                DoseAmount = 2,
                DoseUnit = "doza",
                Frequency = "po potrebi",
                StartDate = new DateTime(2019, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2023, 9, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Prescription
            {
                PatientId = p2.Id,
                ConditionId = conditions[3].Id,
                MedicationId = medications[3].Id,
                DoseAmount = 1,
                DoseUnit = "tableta",
                Frequency = "1 put dnevno",
                StartDate = new DateTime(2022, 2, 20, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        if (doctors.Count >= 5)
        {
            db.SpecialistAppointments.AddRange(
                new SpecialistAppointment
                {
                    PatientId = p0.Id,
                    DoctorId = doctors[1].Id,
                    Type = SpecialistAppointmentType.EKG,
                    ScheduledAt = new DateTime(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc)
                },
                new SpecialistAppointment
                {
                    PatientId = p0.Id,
                    DoctorId = doctors[0].Id,
                    Type = SpecialistAppointmentType.CT,
                    ScheduledAt = new DateTime(2026, 3, 18, 11, 30, 0, DateTimeKind.Utc)
                },
                new SpecialistAppointment
                {
                    PatientId = p1.Id,
                    DoctorId = doctors[2].Id,
                    Type = SpecialistAppointmentType.DERM,
                    ScheduledAt = new DateTime(2026, 4, 2, 14, 0, 0, DateTimeKind.Utc)
                },
                new SpecialistAppointment
                {
                    PatientId = p2.Id,
                    DoctorId = doctors[4].Id,
                    Type = SpecialistAppointmentType.OKO,
                    ScheduledAt = new DateTime(2026, 4, 15, 10, 15, 0, DateTimeKind.Utc)
                },
                new SpecialistAppointment
                {
                    PatientId = p2.Id,
                    DoctorId = doctors[3].Id,
                    Type = SpecialistAppointmentType.DENTA,
                    ScheduledAt = new DateTime(2026, 5, 6, 16, 0, 0, DateTimeKind.Utc)
                }
            );
        }

        await db.SaveChangesAsync();
        System.Console.WriteLine("Demo data seeded successfully.");
    }
}
