using System.Collections.Generic;

namespace C42.Metadata.Schema;

public interface ISchemaCache
{
    bool TryGet(string key, out List<ColumnMetadata>? metadata);
    void Set(string key, List<ColumnMetadata> metadata);
}
