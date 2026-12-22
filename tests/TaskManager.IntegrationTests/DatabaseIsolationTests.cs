using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TaskManager.Infrastructure.Data;

namespace TaskManager.IntegrationTests;

public class DatabaseIsolationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Production_ShouldRejectMissingConnectionString(string? connectionString)
    {
        using var factory = CreateProductionFactory(connectionString);

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Equal(
            "ConnectionStrings:DefaultConnection must be configured for non-Development environments.",
            exception.Message);
    }

    [Fact]
    public void Production_ShouldConfigureSqlServerWithoutConnectingAtStartup()
    {
        // An intentionally unreachable local endpoint; no real database or credentials.
        using var factory = CreateProductionFactory(
            "Server=127.0.0.1,1;Database=TaskManagerConfigurationTest;Integrated Security=true;Connect Timeout=1");
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", db.Database.ProviderName);
        Assert.Single(scope.ServiceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()
            .Extensions.Where(extension => extension.Info.IsDatabaseProvider));
    }

    private static WebApplicationFactory<Program> CreateProductionFactory(string? connectionString) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = connectionString
                }));
        });

    [Fact]
    public void TestHost_ShouldUseOnlyInMemoryProviderOutsideDevelopment()
    {
        using var factory = new CustomWebApplicationFactory();
        using var scope = factory.Services.CreateScope();
        var environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<AppDbContext>>();

        Assert.Equal("Testing", environment.EnvironmentName);
        Assert.Equal("Microsoft.EntityFrameworkCore.InMemory", db.Database.ProviderName);
        Assert.Single(options.Extensions.Where(extension => extension.Info.IsDatabaseProvider));
    }
}
