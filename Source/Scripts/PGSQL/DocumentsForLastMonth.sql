SELECT
    o.order_id as OrderID,
    o.customer_id as CustomerID,
    o.order_date as OrderDate,
    od.product_id as ProductID,
    od.quantity as Quantity,
    od.unit_price as UnitPrice
FROM orders o
    JOIN order_details od ON o.order_id = od.order_id
    -- WHERE created_at >= NOW() - INTERVAL '1 month'
    -- WHERE order_date >= '1996-08-22'::date - INTERVAL '1 month'  AND order_date <  '1996-08-22'::date
