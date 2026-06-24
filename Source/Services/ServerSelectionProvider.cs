using System;
using System.Collections.ObjectModel;
using System.Linq;
using AsyncAwaitBestPractices;
using C42.Options;
using C42.StateChannel;
using C42.StateKeys;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Options;

namespace C42.Services;

public partial class ServerSelectionProvider : ObservableObject
{
    private readonly IOptions<DataConnection> _dataConnection;
    private readonly IWritableOptions<LocalSettings> _localSettings;

    public ServerSelectionProvider(
        ISharedState sharedState,
        IOptions<DataConnection> dataConnection,
        IWritableOptions<LocalSettings> localSettings)
    {
        _dataConnection = dataConnection;
        _localSettings = localSettings;

        Initialize();
        sharedState.Subscribe(SharedStateKeys.SelectedServerName, SelectedServerChanged);
    }

    private void Initialize()
    {
        _dataConnection.Value.Connections.ForEach(x => Servers.Add(x.Name));
        SetValues(_localSettings.Value.Connection.Name);
    }

    private void SelectedServerChanged(string? value)
    {
        if (string.IsNullOrEmpty(value)) return;

        SetValues(value);

        var connection = _dataConnection.Value.Connections.FirstOrDefault(x => x.Name == value);
        if (connection == null) return;
        if (connection.Name == _localSettings.Value.Connection.Name) return;
        _localSettings.UpdateAsync(x => x.Connection = connection).SafeFireAndForget();
    }

    private void SetValues(string value)
    {
        var idx = Servers.FirstOrDefault(x => x == value)
                  ?? throw new InvalidOperationException("Default server not found in list");
        SelectedServer = value;
        SelectedServerIndex = Servers.IndexOf(idx);
    }

    public ObservableCollection<string> Servers { get; } = [];
    public string? SelectedServer;
    public int SelectedServerIndex = -1;
}
