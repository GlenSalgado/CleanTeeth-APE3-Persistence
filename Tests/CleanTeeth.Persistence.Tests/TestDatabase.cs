using Microsoft.EntityFrameworkCore;

namespace CleanTeeth.Persistence.Tests;

public static class TestDatabase
{
    private static readonly string ConnectionString = BuildConnectionString();

    private static string BuildConnectionString()
    {
        var serverConnection = Environment.GetEnvironmentVariable("CLEAN_TEETH_SQLSERVER")
            ?? @"Server=.;Trusted_Connection=True;TrustServerCertificate=True;";

        return $"{serverConnection.TrimEnd(';')};Database=CleanTeethTests;";
    }

    public static CleanTeethDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<CleanTeethDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new CleanTeethDbContext(options);
    }
}
