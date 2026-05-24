using Microsoft.Data.SqlClient;

namespace SourceGenerator.Api.Seeders;

[AppSeeder(Priority = 1)]
public class OtherUserSeed : IAppSeeder
{
    public void Seed(SqlConnection conn)
    {
        Console.WriteLine("Seeding other users");
    }
}