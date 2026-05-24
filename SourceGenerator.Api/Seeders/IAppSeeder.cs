using Microsoft.Data.SqlClient;

namespace SourceGenerator.Api.Seeders;

public interface IAppSeeder
{
    void Seed(SqlConnection conn);
}

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class AppSeederAttribute : Attribute
{
    public int Priority { get; set; } = 0;
}