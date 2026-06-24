using System.Collections.Generic;
using C42.StateChannel;
using FluentAvalonia.UI.Controls;

namespace C42.StateKeys;

public static class SharedStateKeys
{
    public static readonly SharedStateKey<bool> HomeButtonEnabled = new("toolbar.home.button");
    public static readonly SharedStateKey<FANavigationViewItem?> NavigationViewItem = new("navigation.view.item");
    public static readonly SharedStateKey<string?> SelectedServerName = new("server.name");
    public static readonly SharedStateKey<Dictionary<string, object>?> SelectedDocument = new("documents.selected");
}
