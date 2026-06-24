using System;

namespace C42.Options;

[Serializable]
public class LocalSettingsRoot
{
    public LocalSettings LocalSettings { get; set; } = new();
}

[Serializable]
public class LocalSettings
{
    public Appearance Appearance { get; set; } = new();
    public Connection Connection { get; set; } = new();
}
