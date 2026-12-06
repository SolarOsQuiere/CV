using System.Reflection;
using Microsoft.AspNetCore.Components;

namespace Solar.Storybook.Infrastructure;

public sealed record ApiParameter(string Name, string Type, bool Required, string Default);

/// <summary>Lee por reflexion los [Parameter] de un componente para la tabla de API.</summary>
public static class ApiReader
{
    public static IReadOnlyList<ApiParameter> Parameters(Type component)
    {
        object? instance = null;
        try { instance = Activator.CreateInstance(component); } catch { /* componentes con DI: sin valores por defecto */ }

        return component
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetCustomAttribute<ParameterAttribute>() is not null)
            .OrderByDescending(p => p.GetCustomAttribute<EditorRequiredAttribute>() is not null)
            .ThenBy(p => p.Name)
            .Select(p => new ApiParameter(
                p.Name,
                TypeName(p.PropertyType),
                p.GetCustomAttribute<EditorRequiredAttribute>() is not null,
                DefaultOf(p, instance)))
            .ToList();
    }

    private static string DefaultOf(PropertyInfo property, object? instance)
    {
        if (instance is null) return "";
        var value = property.GetValue(instance);
        return value switch
        {
            null => "",
            string s => s.Length == 0 ? "" : $"\"{s}\"",
            bool b => b ? "true" : "false",
            Enum e => e.ToString(),
            System.Collections.IEnumerable => "",
            Delegate => "",
            _ => value.ToString() ?? ""
        };
    }

    public static string TypeName(Type type)
    {
        var nullable = Nullable.GetUnderlyingType(type);
        if (nullable is not null) return TypeName(nullable) + "?";

        if (type == typeof(string)) return "string";
        if (type == typeof(bool)) return "bool";
        if (type == typeof(int)) return "int";

        if (!type.IsGenericType) return type.Name;

        var name = type.Name[..type.Name.IndexOf('`')];
        return $"{name}<{string.Join(", ", type.GetGenericArguments().Select(TypeName))}>";
    }
}
