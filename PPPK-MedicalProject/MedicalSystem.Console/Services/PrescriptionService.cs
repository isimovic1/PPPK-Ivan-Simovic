using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MedicalSystem.ConsoleApp.Services;

public class PrescriptionService
{
    private readonly MedicalContext _db;

    public string? LastError { get; private set; }

    public PrescriptionService(MedicalContext db)
    {
        _db = db;
    }

    public async Task<List<Prescription>> GetAllAsync()
    {
        return await _db.Prescriptions
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Prescription?> GetByIdAsync(int id)
    {
        return await _db.Prescriptions.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> CreateAsync(Prescription pr)
    {
        LastError = null;
        _db.Prescriptions.Add(pr);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "create prescription");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Prescription pr)
    {
        LastError = null;
        _db.Prescriptions.Update(pr);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "update prescription");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LastError = null;

        var pr = await GetByIdAsync(id);
        if (pr == null)
        {
            LastError = "Prescription not found.";
            return false;
        }

        _db.Prescriptions.Remove(pr);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "delete prescription");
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
