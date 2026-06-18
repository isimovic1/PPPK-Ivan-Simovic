using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MedicalSystem.ConsoleApp.Services;

public class MedicationService
{
    private readonly MedicalContext _db;

  
    public string? LastError { get; private set; }

    public MedicationService(MedicalContext db)
    {
        _db = db;
    }

    public async Task<List<Medication>> GetAllAsync()
    {
        
        return await _db.Medications
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<Medication?> GetByIdAsync(int id)
    {
        
        return await _db.Medications.FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> CreateAsync(Medication m)
    {
        LastError = null;

     
        _db.Medications.Add(m);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            
            LastError = ExplainDbUpdateException(ex, "create medication");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Medication m)
    {
        LastError = null;

      
        _db.Medications.Update(m);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            
            LastError = ExplainDbUpdateException(ex, "update medication");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LastError = null;

        var med = await GetByIdAsync(id);
        if (med == null)
        {
            LastError = "Medication not found.";
            return false;
        }

       
        _db.Medications.Remove(med);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
      
            LastError = ExplainDbUpdateException(ex, "delete medication");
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
