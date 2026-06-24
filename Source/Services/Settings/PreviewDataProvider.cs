using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace C42.Services;

public sealed class PreviewDataProvider : IPreviewDataProvider
{
    private readonly IReadOnlyDictionary<PreviewDataSet, Func<object>> _factories =
        new Dictionary<PreviewDataSet, Func<object>>
        {
            [PreviewDataSet.AccentColorTable] = CreateAccentColorTable
        };

    public ObservableCollection<T> GetCollection<T>(PreviewDataSet dataSet)
    {
        if (!_factories.TryGetValue(dataSet, out var factory))
            throw new ArgumentOutOfRangeException(nameof(dataSet), dataSet, null);

        var result = factory();

        if (result is ObservableCollection<T> collection)
            return collection;

        throw new InvalidOperationException(
            $"{dataSet} preview data has type {result.GetType().FullName}, but {typeof(ObservableCollection<T>).FullName} was requested");
    }

    private static ObservableCollection<PreviewPerson> CreateAccentColorTable()
    {
        return
        [
            new PreviewPerson("John", "Doe", 55),
            new PreviewPerson("Jane", "Doe", 55),
            new PreviewPerson("Bob", "Smith", 13),
            new PreviewPerson("Alice", "Johnson", 24),
            new PreviewPerson("Charlie", "Brown", 99),
            new PreviewPerson("David", "Williams", 61),
            new PreviewPerson("Eve", "Jones", 13),
            new PreviewPerson("Frank", "Miller", 9),
            new PreviewPerson("Grace", "Davis", 40),
            new PreviewPerson("Henry", "Thomas", 40),
        ];
    }
}
