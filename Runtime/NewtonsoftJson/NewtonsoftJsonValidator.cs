#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JsonKnownTypes;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

public static class NewtonsoftJsonValidator
{
    public static void Validate(out List<string> errors)
    {
        errors = new List<string>();

        var bases = FindBases();
        if (bases.Count == 0) { return; }

        var thisTypeNames = CollectThisTypeNames();
        foreach (var baseType in bases)
        {
            ValidateHierarchy(baseType, thisTypeNames, errors);
        }
    }

    /// <summary>Maps every type carrying [JsonKnownThisType] to its discriminator.</summary>
    private static Dictionary<Type, string> CollectThisTypeNames()
    {
        var names = new Dictionary<Type, string>();
        foreach (var type in TypeCache.GetTypesWithAttribute<JsonKnownThisTypeAttribute>())
        {
            var attr = type.GetCustomAttribute<JsonKnownThisTypeAttribute>(false);
            if (attr != null)
            {
                names[type] = attr.Discriminator;
            }
        }
        return names;
    }

    /// <summary>Finds every base type that uses JsonKnownTypesConverter.</summary>
    private static HashSet<Type> FindBases()
    {
        var bases = new HashSet<Type>();
        foreach (var type in TypeCache.GetTypesWithAttribute<JsonConverterAttribute>())
        {
            var converterType = type.GetCustomAttribute<JsonConverterAttribute>(false)?.ConverterType;
            if (converterType is { IsGenericType: true }
                && converterType.GetGenericTypeDefinition() == typeof(JsonKnownTypesConverter<>))
            {
                bases.Add(converterType.GetGenericArguments()[0]);
            }
        }
        return bases;
    }

    private static void ValidateHierarchy(Type baseType, Dictionary<Type, string> thisTypeNames, List<string> errors)
    {
        var typeByName = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
        var namedTypes = new HashSet<Type>();

        void Error(string message) => errors.Add($"[{baseType.Name}] {message}");

        void Register(Type type, string name, string source)
        {
            if (!namedTypes.Add(type))
            {
                Error($"{type.FullName} is registered more than once ({source}).");
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                Error($"{type.FullName} has an empty discriminator ({source}).");
                return;
            }
            if (!typeByName.TryAdd(name, type))
            {
                Error($"'{name}' is used by both {typeByName[name].FullName} and {type.FullName} ({source}).");
            }
        }

        // Names from [JsonKnownThisType] on the types themselves
        var concreteTypes = TypeCache.GetTypesDerivedFrom(baseType)
            .Append(baseType)
            .Where(t => !t.IsAbstract) // interfaces count as abstract
            .ToList();

        foreach (var type in concreteTypes)
        {
            if (thisTypeNames.TryGetValue(type, out var name))
            {
                Register(type, name, "JsonKnownThisType");
            }
        }

        // Names from [JsonKnownType(typeof(X), "name")] on the base
        foreach (var attr in baseType.GetCustomAttributes<JsonKnownTypeAttribute>(false))
        {
            if (baseType.IsAssignableFrom(attr.Type))
            {
                Register(attr.Type, attr.Discriminator, "JsonKnownType");
            }
            else
            {
                Error($"JsonKnownType points at {attr.Type.FullName}, which doesn't derive from the base.");
            }
        }

        // Every concrete type needs a name from one of the two sources
        foreach (var type in concreteTypes.Where(t => !namedTypes.Contains(t)))
        {
            Error($"{type.FullName} has no discriminator.");
        }
    }

    [InitializeOnLoadMethod]
    private static void RunOnReload()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { return; }
        Validate(out var errors);
        foreach (var error in errors)
        {
            Debug.LogError(error);
        }
    }
}
#endif