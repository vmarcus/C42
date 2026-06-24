using System;

namespace C42.Metadata;

public class ColumnMetadata
{
    public required string Name { get; init; }
    public string? FieldIdentity { get; init; }
    public string? FieldAlias { get; init; }
    public Type? FieldType { get; init; }
    public string? DataTypeName { get; init; }
    public bool IsNullable { get; init; }
    public int? NumericScale { get; init; }
    public int? NumericPrecision { get; init; }
    public bool CanSort { get; set; }
    public bool CanFilter { get; set; }
    public bool CanGroup { get; set; }
    public bool CanHide { get; set; }
    public bool IsVisible { get; set; }
    public double? Width { get; set; }
}
