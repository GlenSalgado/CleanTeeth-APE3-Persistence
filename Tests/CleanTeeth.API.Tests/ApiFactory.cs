using CleanTeeth.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace CleanTeeth.API.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private static readonly string ConnectionString = BuildConnectionString();

    private static string BuildConnectionString()
    {
        var serverConnection = Environment.GetEnvironmentVariable("CLEAN_TEETH_SQLSERVER")
            ?? @"Server=.;Trusted_Connection=True;TrustServerCertificate=True;";

        return $"{serverConnection.TrimEnd(';')};Database=CleanTeethApiTests;";
    }

    public static CleanTeethDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<CleanTeethDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new CleanTeethDbContext(options);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting(
            "ConnectionStrings:CleanTeethConnectionString", ConnectionString);
    }
}
