
# E-Commerce Database Normalization

## 1. Introduction

Database normalization is the process of organizing database tables to reduce data duplication and improve data consistency.

The E-Commerce database is designed using the following normal forms:

- First Normal Form (1NF)
- Second Normal Form (2NF)
- Third Normal Form (3NF)

## 2. First Normal Form (1NF)

### Rules

- Each column must contain atomic values.
- Each row must be uniquely identifiable.
- Repeating groups must be eliminated.

### Problem

An order table containing multiple products in a single column violates 1NF.

Example:

| OrderId | Products |
|---|---|
| 101 | Laptop, Mouse |

### Solution

Each product is stored as a separate order item.

| OrderId | ProductId | Quantity |
|---|---|---|
| 101 | 1 | 1 |
| 101 | 2 | 2 |

### Application in E-Commerce

- ORDER_ITEM stores individual order products.
- CART_ITEM stores individual cart products.
- ADDRESS stores individual customer addresses.

## 3. Second Normal Form (2NF)

### Rules

- The table must satisfy 1NF.
- Every non-key attribute must depend on the entire candidate key.

### Problem

Consider a table with a composite key (OrderId, ProductId).

CustomerName depends only on OrderId.
ProductName depends only on ProductId.
Quantity depends on both OrderId and ProductId.

This creates partial dependencies.

### Solution

Separate the data into:

- ORDER: stores order-level information.
- PRODUCT: stores product-level information.
- ORDER_ITEM: stores order-product relationship and quantity.

### Application in E-Commerce

- ORDER stores customer and order details.
- PRODUCT stores product details.
- ORDER_ITEM stores product quantity and purchase-time price.
- CART_ITEM stores cart-product relationships.

## 4. Third Normal Form (3NF)

### Rules

- The table must satisfy 2NF.
- Non-key attributes must not depend on other non-key attributes.

### Problem

If customer and address details are stored together, address information may be repeated for customers or across their orders.

### Solution

Separate customer and address information.

CUSTOMER stores customer information.

ADDRESS stores address information and references CUSTOMER using CustomerId.

### Application in E-Commerce

- CUSTOMER stores customer details.
- ADDRESS stores address details.
- CATEGORY stores category details.
- PRODUCT stores product details.
- PAYMENT stores payment details.
- SHIPMENT stores shipment details.

## 5. Final Normalized Tables

The E-Commerce database contains the following tables:

1. CUSTOMER
2. ADDRESS
3. CATEGORY
4. PRODUCT
5. CART
6. CART_ITEM
7. ORDER
8. ORDER_ITEM
9. PAYMENT
10. SHIPMENT

## 6. Benefits of Normalization

- Reduces duplicate data.
- Improves data consistency.
- Prevents update anomalies.
- Prevents insertion anomalies.
- Prevents deletion anomalies.
- Makes database maintenance easier.

## 7. Conclusion

The E-Commerce database is designed to satisfy 1NF, 2NF and 3NF.

Related information is stored in separate tables, and relationships are maintained using primary keys and foreign keys.

## 8. Additional Database Design Decisions

### Primary Keys

Each entity has its own primary key.

Examples:
- CustomerId
- CategoryId
- ProductId
- OrderId

These keys uniquely identify records.

### Foreign Keys

Foreign keys maintain relationships between entities.

Examples:
- Product.CategoryId references Category.CategoryId.
- Address.CustomerId references Customer.CustomerId.
- Order.CustomerId references Customer.CustomerId.
- CartItem.ProductId references Product.ProductId.
- OrderItem.OrderId references Order.OrderId.

### Unique Constraints

Unique constraints prevent duplicate values where required.

Examples:
- Customer.Email
- Category.CategoryName
- Cart.CustomerId
- Payment.OrderId
- Shipment.OrderId

### Check Constraints

Check constraints protect the database from invalid values.

Examples:
- Product.Price > 0
- Product.StockQuantity >= 0
- CartItem.Quantity > 0
- OrderItem.Quantity > 0

### Indexing

Indexes improve query performance for frequently searched,
filtered and sorted columns.

Product catalogue indexes include:
- ProductName
- Price
- IsActive, CategoryId and Price as a composite index

Indexes improve read performance but also introduce storage
and write-maintenance overhead.

### EF Core Code First

The database schema is managed through EF Core Code First.

The development process is:

1. Create entity classes.
2. Configure relationships and constraints in ApplicationDbContext.
3. Generate migrations.
4. Apply migrations to SQL Server.
5. Verify the resulting database schema.

## 9. Conclusion

The database design combines normalization, primary keys,
foreign keys, unique constraints, check constraints and indexes.

EF Core migrations maintain the database schema consistently
with the application's entity model.
