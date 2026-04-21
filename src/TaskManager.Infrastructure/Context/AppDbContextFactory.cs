using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace TaskManager.Infrastructure.Context;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var solutionDirectory = FindSolutionDirectory();
        var apiDirectory = Path.Combine(solutionDirectory, "src", "TaskManager.API");

        var environmentName =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ??
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ??
            "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:Default não configurada. Defina via appsettings ou variável de ambiente ConnectionStrings__Default.");
        }

        var serverVersion = TryGetServerVersion(configuration, connectionString);

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseMySql(
            connectionString,
            serverVersion,
            mySqlOptions => mySqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string FindSolutionDirectory()
    {
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current is not null)
        {
            var slnPath = Path.Combine(current.FullName, "TaskManager.sln");
            if (File.Exists(slnPath))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException("Não foi possível localizar TaskManager.sln para resolver o caminho do projeto TaskManager.API.");
    }

    private static ServerVersion TryGetServerVersion(IConfiguration configuration, string connectionString)
    {
        var value = configuration["MySql:ServerVersion"]?.Trim();
        if (!string.IsNullOrWhiteSpace(value) && Version.TryParse(value, out var version))
        {
            return new MySqlServerVersion(version);
        }

        return new MySqlServerVersion(new Version(8, 0, 0));
    }
}
