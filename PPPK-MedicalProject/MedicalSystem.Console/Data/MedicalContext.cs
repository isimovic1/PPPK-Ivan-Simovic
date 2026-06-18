using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MedicalSystem.ConsoleApp.Data;

public class MedicalContext : DbContext
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Condition> Conditions => Set<Condition>();
    public DbSet<PatientCondition> PatientConditions => Set<PatientCondition>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<SpecialistAppointment> SpecialistAppointments => Set<SpecialistAppointment>();

    public MedicalContext(DbContextOptions<MedicalContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Konstrejnti (junik i required)
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.Oib)
            .IsUnique();

        modelBuilder.Entity<Condition>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<Medication>()
            .HasIndex(m => m.Name)
            .IsUnique();

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.Property(d => d.FirstName).IsRequired();
            entity.Property(d => d.LastName).IsRequired();
            entity.Property(d => d.Specialization).IsRequired();
        });

        modelBuilder.Entity<Condition>(entity =>
        {
            entity.Property(c => c.Name).IsRequired();
        });


        modelBuilder.Entity<Medication>(entity =>
        {
            entity.Property(m => m.Name).IsRequired();
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.Property(p => p.DoseAmount).IsRequired();
            entity.Property(p => p.DoseUnit).IsRequired();
            entity.Property(p => p.Frequency).IsRequired();
            entity.Property(p => p.StartDate).IsRequired();
        });

        modelBuilder.Entity<PatientCondition>(entity =>
        {
            entity.Property(pc => pc.StartDate).IsRequired();
        });

        modelBuilder.Entity<SpecialistAppointment>(entity =>
        {
            entity.Property(a => a.ScheduledAt).IsRequired();
        });




        // vveze
        modelBuilder.Entity<PatientCondition>()
            .HasOne(pc => pc.Patient)
            .WithMany(p => p.Conditions)
            .HasForeignKey(pc => pc.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PatientCondition>()
            .HasOne(pc => pc.Condition)
            .WithMany(c => c.PatientConditions)
            .HasForeignKey(pc => pc.ConditionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prescription>()
            .HasOne(pr => pr.Patient)
            .WithMany(p => p.Prescriptions)
            .HasForeignKey(pr => pr.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Prescription>()
            .HasOne(pr => pr.Condition)
            .WithMany(c => c.Prescriptions)
            .HasForeignKey(pr => pr.ConditionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prescription>()
            .HasOne(pr => pr.Medication)
            .WithMany(m => m.Prescriptions)
            .HasForeignKey(pr => pr.MedicationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SpecialistAppointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SpecialistAppointment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

