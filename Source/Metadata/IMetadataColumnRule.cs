using Avalonia.Controls;

namespace C42.Metadata;

public interface IMetadataColumnRule
{
    bool CanHandle(ColumnMetadata meta);
    DataGridColumn Create(ColumnMetadata meta);
}
