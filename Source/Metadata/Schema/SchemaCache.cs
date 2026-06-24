using System.Collections.Concurrent;
using System.Collections.Generic;

namespace C42.Metadata.Schema;

public sealed class SchemaCache : ISchemaCache
{
    private readonly ConcurrentDictionary<string, List<ColumnMetadata>?> _cache = new();

    public bool TryGet(string key, out List<ColumnMetadata>? metadata)
        => _cache.TryGetValue(key, out metadata);

    public void Set(string key, List<ColumnMetadata> metadata)
        => _cache[key] = metadata;
}
