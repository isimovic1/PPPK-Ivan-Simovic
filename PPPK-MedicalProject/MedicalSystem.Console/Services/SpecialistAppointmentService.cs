using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MedicalSystem.ConsoleApp.Services;

public class SpecialistAppointmentService
{
    private readonly MedicalContext _db;

    public string? LastError { get; private set; }

    public SpecialistAppointmentService(MedicalContext db)
    {
        _db = db;
    }

    public async Task<List<SpecialistAppointment>> GetAllAsync()
    {
        return await _db.SpecialistAppointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync();
    }

    public async Task<SpecialistAppointment?> GetByIdAsync(int id)
    {
        return await _db.SpecialistAppointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> CreateAsync(SpecialistAppointment a)
    {
        LastError = null;
        _db.SpecialistAppointments.Add(a);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "create appointment");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(SpecialistAppointment a)
    {
        LastError = null;
        _db.SpecialistAppointments.Update(a);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "update appointment");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LastError = null;

        var appt = await _db.SpecialistAppointments.FirstOrDefaultAsync(x => x.Id == id);
        if (appt == null)
        {
            LastError = "Appointment not found.";
            return false;
        }

        _db.SpecialistAppointments.Remove(appt);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "delete appointment");
            return false;
        }
    }

    private static string ExplainDbUpdateException(DbUpdateException ex, string operation)
    {
        var baseEx = ex.GetBaseException();

        if (baseEx is PostgresException pg)
        {
            return pg.SqlState switch
            {
                "23505" => $"DB UNIQUE violation: {pg.ConstraintName ?? "unique constraint"} (detail: {pg.Detail ?? "n/a"})",
                "23503" => $"DB FK violation: {pg.ConstraintName ?? "foreign key"} (detail: {pg.Detail ?? "n/a"})",
                "23502" => $"DB NOT NULL violation: column '{pg.ColumnName ?? "unknown"}' (detail: {pg.Detail ?? "n/a"})",
                _ => $"DB error ({pg.SqlState}) during {operation}: {pg.MessageText}"
            };
        }

        return $"DB error during {operation}: {baseEx.Message}";
    }
}
