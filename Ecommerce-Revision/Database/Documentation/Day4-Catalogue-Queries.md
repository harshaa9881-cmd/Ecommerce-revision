
# Day 4 — SQL Search, Filtering, Sorting and Pagination

## 1. Objective

Practice SQL queries used by an E-Commerce product catalogue.

Topics:
- Search
- Filtering
- Sorting
- Pagination
- Aggregate functions
- Grouping
- Indexing

## 2. Search Products

Search by product name:

```sql
SELECT ProductId, ProductName, Price
FROM Products
WHERE ProductName LIKE '%mouse%';
```

Search by product name or description:

```sql
SELECT ProductId, ProductName, Description, Price
FROM Products
WHERE ProductName LIKE '%wireless%'
   OR Description LIKE '%wireless%';
```

## 3. Filter Products

Filter active products:

```sql
SELECT *
FROM Products
WHERE IsActive = 1;
```

Filter by category:

```sql
SELECT *
FROM Products
WHERE CategoryId = 1;
```

Filter by minimum price:

```sql
SELECT *
FROM Products
WHERE Price >= 500;
```

Filter by price range:

```sql
SELECT *
FROM Products
WHERE Price BETWEEN 500 AND 2000;
```

Combined filters:

```sql
SELECT *
FROM Products
WHERE IsActive = 1
  AND CategoryId = 1
  AND Price BETWEEN 500 AND 2000;
```

## 4. Sort Products

Sort by product name:

```sql
SELECT *
FROM Products
ORDER BY ProductName ASC;
```

Sort by price from highest to lowest:

```sql
SELECT *
FROM Products
ORDER BY Price DESC;
```

Sort by stock quantity:

```sql
SELECT *
FROM Products
ORDER BY StockQuantity ASC;
```

## 5. Pagination

Display the first 10 products:

```sql
SELECT *
FROM Products
ORDER BY ProductId
OFFSET 0 ROWS
FETCH NEXT 10 ROWS ONLY;
```

Display the next 10 products:

```sql
SELECT *
FROM Products
ORDER BY ProductId
OFFSET 10 ROWS
FETCH NEXT 10 ROWS ONLY;
```

For page-based pagination:

```sql
DECLARE @PageNumber INT = 2;
DECLARE @PageSize INT = 10;

SELECT *
FROM Products
ORDER BY ProductId
OFFSET (@PageNumber - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY;
```

## 6. Count and Aggregate Functions

Count all products:

```sql
SELECT COUNT(*) AS TotalProducts
FROM Products;
```

Find the minimum and maximum price:

```sql
SELECT
    MIN(Price) AS MinimumPrice,
    MAX(Price) AS MaximumPrice
FROM Products;
```

Find average product price:

```sql
SELECT AVG(Price) AS AveragePrice
FROM Products;
```

Find product count by category:

```sql
SELECT
    c.CategoryName,
    COUNT(p.ProductId) AS TotalProducts
FROM Categories c
LEFT JOIN Products p
    ON c.CategoryId = p.CategoryId
GROUP BY c.CategoryName;
```

## 7. Verify Product Catalogue Indexes

Display indexes on the Products table:

```sql
EXEC sp_helpindex 'Products';
```

Display the SQL execution plan in SQL Server Management Studio
to compare query plans before and after indexing.

## 8. Concepts Learned

- LIKE performs pattern-based searching.
- WHERE applies filtering conditions.
- BETWEEN filters values within a range.
- ORDER BY sorts query results.
- OFFSET skips a specified number of rows.
- FETCH NEXT limits the number of returned rows.
- COUNT, MIN, MAX and AVG are aggregate functions.
- GROUP BY groups records for aggregate calculations.
- Indexes can improve query performance.
