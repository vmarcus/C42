using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows.Input;

namespace C42.Toolbar;

internal static class ToolbarMetadataCache
{
    private static readonly ConcurrentDictionary<Type, ToolbarContextDescriptor> Cache = new();

    public static ToolbarContextDescriptor GetOrCreate(Type viewModelType)
    {
        return Cache.GetOrAdd(viewModelType, CreateDescriptor);
    }

    private static ToolbarContextDescriptor CreateDescriptor(Type viewModelType)
    {
        var items = new List<ToolbarItemDescriptor>();

        var methods = viewModelType.GetMethods(
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

        foreach (var method in methods)
        {
            var attributes = method.GetCustomAttributes<ToolbarItemAttribute>(inherit: true);

            foreach (var attribute in attributes)
            {
                switch (attribute)
                {
                    case ToolbarButtonAttribute button:
                        items.Add(
                            CreateButtonDescriptor(viewModelType, method, button));
                        break;
                }
            }
        }

        items.Sort(static (x, y) =>
            x.Attribute.Priority.CompareTo(y.Attribute.Priority));

        return new ToolbarContextDescriptor(items);
    }

    private static ToolbarItemDescriptor CreateButtonDescriptor(
        Type viewModelType,
        MethodInfo method,
        ToolbarButtonAttribute attribute)
    {
        var commandPropertyName = ResolveCommandPropertyName(method, attribute);
        var commandAccessor = CreateAccessor<ICommand>(viewModelType, commandPropertyName);

        PropertyAccessor<bool>? visible = null;

        if (!string.IsNullOrWhiteSpace(attribute.VisibleProperty))
        {
            visible = CreateAccessor<bool>(viewModelType, attribute.VisibleProperty);
        }

        PropertyAccessor<bool>? enabled = null;

        if (!string.IsNullOrWhiteSpace(attribute.EnabledProperty))
        {
            enabled = CreateAccessor<bool>(viewModelType, attribute.EnabledProperty);
        }

        return new ToolbarItemDescriptor(attribute, commandAccessor, visible, enabled);
    }

    private static string ResolveCommandPropertyName(MethodInfo method, ToolbarButtonAttribute attribute)
    {
        return !string.IsNullOrWhiteSpace(attribute.CommandProperty)
            ? attribute.CommandProperty
            : $"{method.Name}Command";
    }

    private static PropertyAccessor<T> CreateAccessor<T>(Type viewModelType, string propertyName)
    {
        var property = viewModelType.GetProperty(
            propertyName,
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

        if (property == null)
        {
            throw new InvalidOperationException($"Property '{propertyName}' not found on '{viewModelType.Name}'.");
        }

        if (!typeof(T).IsAssignableFrom(property.PropertyType))
        {
            throw new InvalidOperationException(
                $"Property '{propertyName}' on '{viewModelType.Name}' " +
                $"must implement '{typeof(T).Name}'."
            );
        }

        var parameter = Expression.Parameter(typeof(object), "vm");
        var cast = Expression.Convert(parameter, viewModelType);
        var propertyAccess = Expression.Property(cast, property);
        var convert = Expression.Convert(propertyAccess, typeof(T));
        var getter = Expression.Lambda<Func<object, T>>(convert, parameter).Compile();

        return new PropertyAccessor<T>(propertyName, getter);
    }
}
