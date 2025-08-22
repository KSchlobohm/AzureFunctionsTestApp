using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using MyFunctionApp.Services;

[assembly: FunctionsStartup(typeof(MyFunctionApp.Startup))]

namespace MyFunctionApp
{
    public class Startup : FunctionsStartup
    {
        public override void ConfigureAppConfiguration(IFunctionsConfigurationBuilder builder)
        {
            // Keep default configuration behavior for .NET 6 in-proc samples
        }

        public override void Configure(IFunctionsHostBuilder builder)
        {
            // Register services for dependency injection
            builder.Services.AddSingleton<IMyService, MyService>();
        }
    }
}