using Avalonia.Controls;
using C42.Metadata;
using C42.ViewModels;

namespace C42.Filters;

public interface IFilterControlFactory
{
    bool CanHandle(ColumnMetadata metadata);
    ColumnFilterState CreateState(ColumnMetadata metadata);
    Control CreateControl(ColumnFilterState context);
}
