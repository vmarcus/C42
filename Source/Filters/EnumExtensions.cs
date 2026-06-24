using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;

namespace C42.Filters;

public static class EnumExtensions
{
    private static readonly ConcurrentDictionary<Enum, SymbolAttribute?> Cache = new();

    private static SymbolAttribute? GetAttribute(Enum value)
    {
        return Cache.GetOrAdd(value, v =>
        {
            var type = v.GetType();
            var member = type.GetMember(v.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<SymbolAttribute>();
        });
    }

    public static string GetSymbol(this Enum value)
        => GetAttribute(value)?.Symbol ?? value.ToString();

    public static string GetTooltip(this Enum value)
        => GetAttribute(value)?.Tooltip ?? value.ToString();
}
