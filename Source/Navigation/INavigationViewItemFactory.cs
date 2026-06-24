using System.Collections.Generic;

namespace C42.Navigation;

public interface INavigationViewItemFactory
{
    IReadOnlyList<object> Create(IReadOnlyList<DiscoveredNavigationItem> navigationItems);
}
