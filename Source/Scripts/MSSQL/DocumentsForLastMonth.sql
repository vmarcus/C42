SELECT
    o.OrderID as OrderID,
    o.CustomerID as CustomerID,
    o.OrderDate as OrderDate,
    od.ProductID as ProductID,
    od.Quantity as Quantity,
    od.UnitPrice as UnitPrice,
    o.Settings as Settings,
    o.OrderGUID as OrderGuid,
    o.IsVisible as Visible
    FROM [Orders] o
    JOIN [Order Details] od ON o.OrderID = od.OrderID
    -- WHERE CreatedAt >= DATEADD(MONTH, -1, GETDATE())
    -- WHERE [OrderDate] >= DATEADD(MONTH, -1, '1996-08-22')  AND [OrderDate] <  '1996-08-22'
