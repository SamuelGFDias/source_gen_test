using SourceGenerator.Api.Modules;
using SourceGenerator.Api.Seeders;

var builder = WebApplication.CreateBuilder(args);

builder.RegisterAllModules();

var app = builder.Build();

app.ConfigureAllModules();

app.SeedData();

app.Run();
