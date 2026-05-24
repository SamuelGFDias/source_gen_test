using Microsoft.Data.SqlClient;

namespace SourceGenerator.Api.Seeders;

[AppSeeder(Priority = 0)]
public class AdminUserSeed : IAppSeeder
{
    public void Seed(SqlConnection conn)
    {
        Console.WriteLine("Seeding admin users");
    }
}