using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql; //Za postgres exceptione i sql statuse

namespace MedicalSystem.ConsoleApp.Services;

public class PatientService
{
    private readonly MedicalContext _db;

    
    public string? LastError { get; private set; }

    public PatientService(MedicalContext db)
    {
        _db = db;
    }

    public async Task<List<Patient>> GetAllAsync()
    {
        return await _db.Patients
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync();
    }

    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _db.Patients.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> CreateAsync(Patient p)
    {
        LastError = null;
        _db.Patients.Add(p);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, operation: "create patient");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Patient p)
    {
        LastError = null;
        _db.Patients.Update(p);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, operation: "update patient");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LastError = null;

        var patient = await GetByIdAsync(id);
        if (patient == null)
        {
            LastError = "Patient not found.";
            return false;
        }

        _db.Patients.Remove(patient);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, operation: "delete patient");
            return false;
        }
    }

    private static string ExplainDbUpdateException(DbUpdateException ex, string operation)
    {
        // Npgsql Error kodovi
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
