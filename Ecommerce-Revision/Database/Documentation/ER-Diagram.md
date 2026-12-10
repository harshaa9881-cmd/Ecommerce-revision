
# E-Commerce Database — ER Diagram

## 1. Overview

The E-Commerce database uses a relational database design.

It contains 10 entities:

1. Customer
2. Address
3. Category
4. Product
5. Cart
6. CartItem
7. Order
8. OrderItem
9. Payment
10. Shipment

## 2. Entity Relationship Diagram

```mermaid
erDiagram
    CUSTOMER ||--o{ ADDRESS : has
    CUSTOMER ||--o| CART : owns
    CUSTOMER ||--o{ ORDER : places

    CATEGORY ||--o{ PRODUCT : contains

    CART ||--o{ CART_ITEM : contains
    PRODUCT ||--o{ CART_ITEM : added_to

    ORDER ||--|{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : included_in

    ADDRESS ||--o{ ORDER : used_for_shipping

    ORDER ||--o| PAYMENT : has
    ORDER ||--o| SHIPMENT : has

    CUSTOMER {
        int CustomerId PK
        string FullName
        string Email UK
        string PasswordHash
        string Role
        string PhoneNumber
        bool IsActive
    }

    ADDRESS {
        int AddressId PK
        int CustomerId FK
        string AddressLine
        string City
        string State
        string PostalCode
        string Country
    }

    CATEGORY {
        int CategoryId PK
        string CategoryName UK
        string Description
        bool IsActive
    }

    PRODUCT {
        int ProductId PK
        int CategoryId FK
        string ProductName
        string Description
        decimal Price
        int StockQuantity
        bool IsActive
    }

    CART {
        int CartId PK
        int CustomerId FK
    }

    CART_ITEM {
        int CartItemId PK
        int CartId FK
        int ProductId FK
        int Quantity
    }

    ORDER {
        int OrderId PK
        int CustomerId FK
        int AddressId FK
        decimal TotalAmount
        string OrderStatus
    }

    ORDER_ITEM {
        int OrderItemId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }

    PAYMENT {
        int PaymentId PK
        int OrderId FK
        decimal Amount
        string PaymentMethod
        string PaymentStatus
    }

    SHIPMENT {
        int ShipmentId PK
        int OrderId FK
        string TrackingNumber
        string ShipmentStatus
    }
```

## 3. Relationship Explanation

| Relationship | Cardinality | Explanation |
|---|---|---|
| Customer - Address | One-to-Many | A customer can have multiple addresses. |
| Customer - Cart | One-to-One | A customer can own one cart. |
| Customer - Order | One-to-Many | A customer can place multiple orders. |
| Category - Product | One-to-Many | A category can contain multiple products. |
| Cart - CartItem | One-to-Many | A cart can contain multiple items. |
| Product - CartItem | One-to-Many | A product can appear in multiple carts. |
| Order - OrderItem | One-to-Many | An order contains order items. |
| Product - OrderItem | One-to-Many | A product can appear in multiple orders. |
| Address - Order | One-to-Many | An address can be used for multiple orders. |
| Order - Payment | One-to-One | An order can have one payment record. |
| Order - Shipment | One-to-One | An order can have one shipment record. |

## 4. Keys and Constraints

- Primary keys uniquely identify each record.
- Foreign keys maintain relationships between entities.
- Customer Email is unique.
- CategoryName is unique.
- Cart CustomerId is unique.
- Payment OrderId is unique.
- Shipment OrderId is unique.
- Shipment TrackingNumber is unique when provided.
- Product Price must be greater than zero.
- Product StockQuantity cannot be negative.
- CartItem Quantity must be greater than zero.
- OrderItem Quantity must be greater than zero.

## 5. Design Decisions

- CartItem resolves the many-to-many relationship between Cart and Product.
- OrderItem resolves the many-to-many relationship between Order and Product.
- UnitPrice in OrderItem preserves the product price at purchase time.
- IsActive supports deactivation without physically deleting categories or products.
- Foreign-key delete restrictions protect records referenced by orders and carts.
