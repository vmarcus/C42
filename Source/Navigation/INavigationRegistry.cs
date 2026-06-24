using System.Collections.Generic;

namespace C42.Navigation;

public interface INavigationRegistry
{
    void EnsureRoutesRegistered();
    IReadOnlyList<object> CreateViewItems(NavMenuRegion region);
}
