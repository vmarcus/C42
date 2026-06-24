using System;
using System.Security.Cryptography;
using System.Text;

namespace C42.Metadata.Schema;

public static class SqlSchemaCacheKey
{
    public static string From(string sql)
    {
        var bytes = Encoding.UTF8.GetBytes(sql);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }
}
