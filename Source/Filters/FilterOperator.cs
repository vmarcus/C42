namespace C42.Filters;

public enum FilterOperator
{
    [Symbol("=", "Равно")]
    Equal,

    [Symbol("≠", "Не равно")]
    NotEqual,

    [Symbol(">", "Больше чем")]
    GreaterThan,

    [Symbol("<", "Меньше чем")]
    LessThan,

    [Symbol("≥", "Больше или равно")]
    GreaterOrEqual,

    [Symbol("≤", "Меньше или равно")]
    LessOrEqual,

    [Symbol("∈", "Содержит")]
    Contains,

    [Symbol("∉", "Не содержит")]
    NotContains,

    [Symbol("⊆", "Входит в множество")]
    In,

    [Symbol("⫋", "Не входит в множество")]
    NotIn,

    [Symbol("⇱", "Начинается с")]
    StartsWith,

    [Symbol("⇲", "Заканчивается на")]
    EndsWith
}
