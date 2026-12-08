

\# Day 2 – SQL Practice



\## Tables Used



\### Categories



| Column | Description |

|---|---|

| CategoryId | Primary Key |

| CategoryName | Required and Unique |

| Description | Optional |

| IsActive | Indicates whether category is active |



\### Products



| Column | Description |

|---|---|

| ProductId | Primary Key |

| ProductName | Required |

| Description | Optional |

| Price | Must be greater than 0 |

| StockQuantity | Must be greater than or equal to 0 |

| CategoryId | Foreign Key referencing Categories |

| IsActive | Indicates whether product is active |



\---



\## 1. INSERT



\### Insert a Category



```sql

INSERT INTO Categories (CategoryName, Description, IsActive)

VALUES ('Electronics', 'Electronic products and accessories', 1);

```



\### Insert a Product



```sql

INSERT INTO Products

&#x20;   (CategoryId, ProductName, Description, Price, StockQuantity, IsActive)

VALUES

&#x20;   (

&#x20;       (SELECT CategoryId

&#x20;        FROM Categories

&#x20;        WHERE CategoryName = 'Electronics'),

&#x20;       'Wireless Mouse',

&#x20;       'Wireless optical mouse',

&#x20;       799.00,

&#x20;       50,

&#x20;       1

&#x20;   );

```



\*\*Concept:\*\* INSERT adds a new record to a table.



\---



\## 2. UPDATE



\### Update Category Description



```sql

UPDATE Categories

SET Description = 'Electronics and computer accessories'

WHERE CategoryName = 'Electronics';

```



\### Update Product Price



```sql

UPDATE Products

SET Price = 899.00

WHERE ProductName = 'Wireless Mouse';

```



\*\*Concept:\*\* UPDATE modifies existing records. WHERE specifies which records should change.



\---



\## 3. DELETE



\### Delete an Unreferenced Product



```sql

DELETE FROM Products

WHERE ProductId = 1

&#x20; AND NOT EXISTS (

&#x20;     SELECT 1

&#x20;     FROM CartItems

&#x20;     WHERE CartItems.ProductId = Products.ProductId

&#x20; )

&#x20; AND NOT EXISTS (

&#x20;     SELECT 1

&#x20;     FROM OrderItems

&#x20;     WHERE OrderItems.ProductId = Products.ProductId

&#x20; );

```



Replace `1` with the ProductId of a product that is not referenced by a cart or order.



\*\*Concept:\*\* DELETE removes records. Foreign key constraints prevent deleting products that are still referenced by related records.



\*\*Note:\*\* In a real e-commerce application, deactivating a product using IsActive is often safer than physically deleting it.



\---



\## 4. SELECT



\### Display All Categories



```sql

SELECT \* FROM Categories;

```



\### Display Active Products



```sql

SELECT \*

FROM Products

WHERE IsActive = 1;

```



\### Display Products with Price Greater Than 500



```sql

SELECT ProductId, ProductName, Price

FROM Products

WHERE Price > 500;

```



\### Sort Products by Price



```sql

SELECT ProductName, Price

FROM Products

ORDER BY Price DESC;

```



\*\*Concept:\*\* SELECT retrieves data from database tables.



\---



\## 5. INNER JOIN



\### Display Products with Their Categories



```sql

SELECT

&#x20;   p.ProductId,

&#x20;   p.ProductName,

&#x20;   p.Price,

&#x20;   c.CategoryName

FROM Products p

INNER JOIN Categories c

&#x20;   ON p.CategoryId = c.CategoryId;

```



\*\*Concept:\*\* INNER JOIN returns only records that have matching values in both tables.



Example: A product appears only when its CategoryId matches a CategoryId in Categories.



\---



\## 6. LEFT JOIN



\### Display All Categories and Their Products



```sql

SELECT

&#x20;   c.CategoryId,

&#x20;   c.CategoryName,

&#x20;   p.ProductName,

&#x20;   p.Price

FROM Categories c

LEFT JOIN Products p

&#x20;   ON c.CategoryId = p.CategoryId;

```



\*\*Concept:\*\* LEFT JOIN returns every category, including categories that do not have any products.



For categories without products, product columns will contain NULL.



\---



\## 7. Additional Verification Queries



\### Count Products in Each Category



```sql

SELECT

&#x20;   c.CategoryName,

&#x20;   COUNT(p.ProductId) AS TotalProducts

FROM Categories c

LEFT JOIN Products p

&#x20;   ON c.CategoryId = p.CategoryId

GROUP BY c.CategoryName;

```



\### Find Products with Their Category and Status



```sql

SELECT

&#x20;   p.ProductName,

&#x20;   p.Price,

&#x20;   p.StockQuantity,

&#x20;   p.IsActive,

&#x20;   c.CategoryName

FROM Products p

INNER JOIN Categories c

&#x20;   ON p.CategoryId = c.CategoryId;

```



\---



\## Day 2 Learning Summary



\- INSERT adds records.

\- UPDATE modifies records.

\- DELETE removes records.

\- SELECT retrieves records.

\- INNER JOIN returns matching records.

\- LEFT JOIN returns all records from the left table and matching records from the right table.

\- Primary Keys uniquely identify records.

\- Foreign Keys maintain relationships between tables.

\- UNIQUE constraints prevent duplicate category names.

\- CHECK constraints validate values.

\- IsActive supports soft deactivation.



