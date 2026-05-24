namespace SourceGenerator.Api.Modules;
public interface IAppModule
{
    void RegisterServices(WebApplicationBuilder builder);
    void ConfigurePipeline(WebApplication app);
}

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class AppModuleAttribute : Attribute
{
    public int Priority { get; set; } = 0;
}