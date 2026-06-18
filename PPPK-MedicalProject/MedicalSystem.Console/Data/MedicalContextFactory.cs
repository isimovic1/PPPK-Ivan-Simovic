using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MedicalSystem.ConsoleApp.Data;

public class MedicalContextFactory : IDesignTimeDbContextFactory<MedicalContext>
{
    public MedicalContext CreateDbContext(string[] args)
    {
        
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var cs = config.GetConnectionString("Postgres")
                 ?? throw new InvalidOperationException("Missing ConnectionStrings:Postgres in appsettings.json");

        var options = new DbContextOptionsBuilder<MedicalContext>()
            .UseNpgsql(cs)
            .Options;

        return new MedicalContext(options);
    }
}