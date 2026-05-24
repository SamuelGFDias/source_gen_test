using System.Linq;
using Microsoft.CodeAnalysis;

namespace SourceGenerator.Generators;

internal record struct SeederInfo(string ClassName, int Priority);

internal static class SeederInfoExtensions
{
    public static SeederInfo? GetSeederInfo(this GeneratorAttributeSyntaxContext context)
    {
        if (context.TargetSymbol is not INamedTypeSymbol typeSymbol) return null;

        var attribute =
            context.Attributes.FirstOrDefault(a => a.AttributeClass?.Name is "AppSeederAttribute" or "AppSeeder");

        var priority = 0;
        var priorityArg = attribute?.NamedArguments.FirstOrDefault(kvp => kvp.Key == "Priority");
        if (priorityArg is { Key: not null, Value.Value: int p })
        {
            priority = p;
        }

        return new SeederInfo(typeSymbol.ToDisplayString(), priority);
    }
}