using System;

namespace C42.Filters;

[AttributeUsage(AttributeTargets.Field)]
public sealed class SymbolAttribute(string symbol, string tooltip) : Attribute
{
    public string Symbol { get; } = symbol;
    public string Tooltip { get; } = tooltip;
}
