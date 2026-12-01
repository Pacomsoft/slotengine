using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
namespace SlotEngine.Api.IntegrationTests;



public class SlotEngineWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:SlotEngine"] =
                        "Host=127.0.0.1;Port=1;Database=slotengine_test;Username=test;Password=test"
                });
        });
        return base.CreateHost(builder);
    }
}