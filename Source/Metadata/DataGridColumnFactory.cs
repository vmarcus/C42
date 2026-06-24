using System;
using System.Collections.Generic;
using Avalonia.Controls;

namespace C42.Metadata;

public class DataGridColumnFactory(IEnumerable<IMetadataColumnRule> rules)
{
    public DataGridColumn Create(ColumnMetadata meta)
    {
        foreach (var rule in rules)

        {
            if (rule.CanHandle(meta))
                return rule.Create(meta);
        }

        throw new InvalidOperationException();
    }
}
