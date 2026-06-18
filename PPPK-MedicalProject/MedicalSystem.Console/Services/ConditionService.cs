using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MedicalSystem.ConsoleApp.Services;

public class ConditionService
{
    private readonly MedicalContext _db;

   
    public string? LastError { get; private set; }

    public ConditionService(MedicalContext db)
    {
        _db = db;
    }

    public async Task<List<Condition>> GetAllAsync()
    {
        
        return await _db.Conditions
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Condition?> GetByIdAsync(int id)
    {
        return await _db.Conditions.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> CreateAsync(Condition c)
    {
        LastError = null;

        _db.Conditions.Add(c);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            
            LastError = ExplainDbUpdateException(ex, "create condition");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Condition c)
    {
        LastError = null;

        _db.Conditions.Update(c);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            LastError = ExplainDbUpdateException(ex, "update condition");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        LastError = null;

        var cond = await GetByIdAsync(id);
        if (cond == null)
        {
            LastError = "Condition not found.";
            return false;
        }

      
        _db.Conditions.Remove(cond);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            
            LastError = ExplainDbUpdateException(ex, "delete condition");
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
