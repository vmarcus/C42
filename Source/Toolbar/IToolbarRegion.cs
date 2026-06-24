using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace C42.Toolbar;

public interface IToolbarRegion
{
    ReadOnlyObservableCollection<ToolbarItem> Items { get; }
}
