using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SlotEngine.Infrastructure;
using SlotEngine.Infrastructure.Persistence;

namespace SlotEngine.Api.IntegrationTests;

public class InfrastructureConfigurationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddInfrastructure_WithMissingConnectionString_ThrowsException(string? connectionString)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:SlotEngine"] = connectionString
                })
            .Build();
        // Act & Assert
       Assert.Throws<InvalidOperationException>(() =>
       {
           services.AddInfrastructure(configuration);
       });
    }

    [Fact]
    public void AddInfrastructure_WithValidConnectionString_RegistersDbContext()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:SlotEngine"] = "Host=127.0.0.1;Port=1;Database=slotengine_test;Username=test;Password=test"
                })
            .Build();

        // Act
        services.AddInfrastructure(configuration);
        using var serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true
            }
        );
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SlotEngineDbContext>();

        // Assert
        Assert.NotNull(dbContext);
        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", dbContext.Database.ProviderName);
    }
}