
# Day 5 — Order Management SQL Practice

## 1. Database Schema

The order management module uses the following existing tables:

- Customers
- Addresses
- Orders
- OrderItems
- Payments
- Shipments
- Products
- Carts
- CartItems

The project uses CustomerId instead of UserId because the existing authentication entity is Customer.

Delivery addresses are normalized into the Addresses table. Orders reference an address through AddressId.

## 2. Orders Table

| Column | Purpose |
|---|---|
| OrderId | Primary key |
| CustomerId | Foreign key to Customers |
| AddressId | Foreign key to Addresses |
| OrderDate | Order creation date |
| TotalAmount | Final order amount |
| OrderStatus | Current order status |

## 3. OrderItems Table

| Column | Purpose |
|---|---|
| OrderItemId | Primary key |
| OrderId | Foreign key to Orders |
| ProductId | Foreign key to Products |
| Quantity | Purchased quantity |
| UnitPrice | Product price at purchase time |

UnitPrice stores the historical price. It must not be recalculated from the current Products.Price after an order is placed.

## 4. Payments Table

| Column | Purpose |
|---|---|
| PaymentId | Primary key |
| OrderId | Unique foreign key to Orders |
| Amount | Payment amount |
| PaymentMethod | Card, UPI, NetBanking or CashOnDelivery |
| PaymentStatus | Pending, Successful, Failed or Refunded |

Payment processing is simulated. No real payment gateway is connected.

## 5. Verify Tables and Columns

```sql
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

SELECT
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN
(
    'Orders',
    'OrderItems',
    'Payments',
    'Addresses'
)
ORDER BY TABLE_NAME, ORDINAL_POSITION;
```

## 6. Verify Primary Keys and Foreign Keys

```sql
SELECT
    TABLE_NAME,
    CONSTRAINT_NAME,
    CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
WHERE TABLE_NAME IN
(
    'Orders',
    'OrderItems',
    'Payments',
    'Addresses'
)
ORDER BY TABLE_NAME, CONSTRAINT_TYPE;
```

## 7. Order History Query

```sql
SELECT
    o.OrderId,
    o.CustomerId,
    o.OrderDate,
    o.TotalAmount,
    o.OrderStatus,
    a.AddressLine,
    a.City,
    a.State,
    a.PostalCode
FROM Orders o
INNER JOIN Addresses a
    ON o.AddressId = a.AddressId
ORDER BY o.OrderDate DESC;
```

## 8. Order Item Details

```sql
SELECT
    o.OrderId,
    p.ProductName,
    oi.Quantity,
    oi.UnitPrice,
    oi.Quantity * oi.UnitPrice AS Subtotal
FROM Orders o
INNER JOIN OrderItems oi
    ON o.OrderId = oi.OrderId
INNER JOIN Products p
    ON oi.ProductId = p.ProductId
ORDER BY o.OrderId;
```

## 9. Total Sales

```sql
SELECT
    SUM(TotalAmount) AS TotalSales
FROM Orders
WHERE OrderStatus <> 'Cancelled';
```

## 10. Order Count by Status

```sql
SELECT
    OrderStatus,
    COUNT(*) AS OrderCount
FROM Orders
GROUP BY OrderStatus;
```

## 11. Product-wise Sales

```sql
SELECT
    p.ProductName,
    SUM(oi.Quantity) AS TotalQuantitySold,
    SUM(oi.Quantity * oi.UnitPrice) AS TotalRevenue
FROM OrderItems oi
INNER JOIN Products p
    ON oi.ProductId = p.ProductId
GROUP BY p.ProductName
ORDER BY TotalRevenue DESC;
```

## 12. Transaction — COMMIT

A transaction groups related database operations into one unit.

All operations succeed together when COMMIT is executed.

```sql
BEGIN TRANSACTION;

UPDATE Products
SET StockQuantity = StockQuantity - 1
WHERE ProductId = 1
  AND StockQuantity >= 1;

IF @@ROWCOUNT = 0
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50001, 'Insufficient stock.', 1;
END;

COMMIT TRANSACTION;
```

## 13. Transaction — ROLLBACK

ROLLBACK reverses changes made within the current transaction.

```sql
BEGIN TRANSACTION;

UPDATE Products
SET StockQuantity = StockQuantity - 1
WHERE ProductId = 1;

SELECT *
FROM Products
WHERE ProductId = 1;

ROLLBACK TRANSACTION;
```

The stock quantity returns to its original value.

## 14. ACID Properties

| Property | Meaning |
|---|---|
| Atomicity | All transaction operations succeed or fail together. |
| Consistency | Database constraints remain valid. |
| Isolation | Concurrent transactions do not expose incomplete changes. |
| Durability | Committed changes remain saved. |

## 15. Day 5 Learning Outcomes

- Verified Orders, OrderItems and Payments schema.
- Understood primary keys and foreign keys.
- Practised joins and aggregate queries.
- Understood historical order pricing.
- Practised SQL Server transactions.
- Understood COMMIT and ROLLBACK.
- Reviewed ACID transaction properties.
