namespace SourceGenerator.Api.Modules;

[AppModule(Priority = 4)]
public class SwaggerModule : IAppModule
{
    public void RegisterServices(WebApplicationBuilder builder)
    {
        Console.WriteLine("Running services for SwaggerModule");
    }

    public void ConfigurePipeline(WebApplication app)
    {
        Console.WriteLine("Running pipeline for SwaggerModule");
    }
}