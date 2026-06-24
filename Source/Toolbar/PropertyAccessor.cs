using System;

namespace C42.Toolbar;

public sealed class PropertyAccessor<T>(string propertyName, Func<object, T> getter)
{
    public string PropertyName { get; } = propertyName;
    public Func<object, T> Getter { get; } = getter;
}
