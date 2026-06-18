using MedicalSystem.ConsoleApp.Data;
using MedicalSystem.ConsoleApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MedicalSystem.ConsoleApp.Services;


namespace MedicalSystem.ConsoleApp;

public class Program
{
    public static async Task Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var cs = config.GetConnectionString("Postgres")
                 ?? throw new InvalidOperationException("Missing ConnectionStrings:Postgres in appsettings.json");

        var options = new DbContextOptionsBuilder<MedicalContext>()
            .UseNpgsql(cs)
            .Options;

        await using var db = new MedicalContext(options);

        await db.Database.MigrateAsync();
        await Seeder.SeedDemoDataIfEmptyAsync(db);

        var patientCount = await db.Patients.CountAsync();
        System.Console.WriteLine("Medical System started.");
        System.Console.WriteLine($"Patients in database: {patientCount}");

        var menu = new ConsoleMenu(db);
        await menu.RunAsync();
    }
}
