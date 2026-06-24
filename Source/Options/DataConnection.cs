using System;
using System.Collections.Generic;

namespace C42.Options;

[Serializable]
public class DataConnection
{
    public List<Connection> Connections { get; set; } = [];
}

[Serializable]
public class Connection
{
    public string Name { get; set; } = string.Empty;
    public string DataProvider { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
}
