using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MedicalSystem.ConsoleApp.Services;

public class PatientConditionService
{
    private readonly MedicalContext _db;


    public string? LastError { get; private set; }

    public PatientConditionService(MedicalContext db)
    {
        _db = db;
    }

    public async Task<List<PatientCondition>> GetAllAsync()
    {
    
        return await _db.PatientConditions
            .Include(pc => pc.Patient)
            .Include(pc => pc.Condition)
            .OrderByDescending(pc => pc.StartDate)
            .ToListAsync();
    }

    public async Task<PatientCondition?> GetByIdAsync(int id)
    {
        return await _db.PatientConditions
            .Include(pc => pc.Patient)
            .Include(pc => pc.Condition)
            .FirstOrDefaultAsync(pc => pc.Id == id);
    }

    public async Task<bool> CreateAsync(PatientCondition pc)
    {
        LastError = null;

        _db.PatientConditions.Add(pc);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            
            LastError = ExplainDbUpdateException(ex, "create patient-condition");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(PatientCondition pc)
    {
        LastError = null;

        _db.PatientConditions.Update(pc);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "update patient-condition");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LastError = null;

        var entity = await _db.PatientConditions.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
        {
            LastError = "PatientCondition not found.";
            return false;
        }

        _db.PatientConditions.Remove(entity);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "delete patient-condition");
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
