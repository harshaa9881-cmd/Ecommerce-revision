
# E-Commerce Database Design

## 1. Overview

This database is designed for an E-Commerce application.

It manages customers, addresses, categories, products, shopping carts, orders, payments and shipments.

## 2. Entities and Attributes

### CUSTOMER
- CustomerId (PK)
- FullName
- Email (Unique)
- PasswordHash
- PhoneNumber
- CreatedAt

### ADDRESS
- AddressId (PK)
- CustomerId (FK)
- AddressLine
- City
- State
- PostalCode
- Country

### CATEGORY
- CategoryId (PK)
- CategoryName
- Description

### PRODUCT
- ProductId (PK)
- CategoryId (FK)
- ProductName
- Description
- Price
- StockQuantity

### CART
- CartId (PK)
- CustomerId (FK, Unique)
- CreatedAt

### CART_ITEM
- CartItemId (PK)
- CartId (FK)
- ProductId (FK)
- Quantity

### ORDER
- OrderId (PK)
- CustomerId (FK)
- AddressId (FK)
- OrderDate
- TotalAmount
- OrderStatus

### ORDER_ITEM
- OrderItemId (PK)
- OrderId (FK)
- ProductId (FK)
- Quantity
- UnitPrice

### PAYMENT
- PaymentId (PK)
- OrderId (FK, Unique)
- Amount
- PaymentMethod
- PaymentStatus

### SHIPMENT
- ShipmentId (PK)
- OrderId (FK, Unique)
- TrackingNumber
- ShipmentStatus
- ShippedDate

## 3. Entity Relationship Diagram

```mermaid
erDiagram
    CUSTOMER ||--o{ ADDRESS : has
    CUSTOMER ||--o| CART : owns
    CUSTOMER ||--o{ ORDER : places

    CATEGORY ||--o{ PRODUCT : contains

    CART ||--o{ CART_ITEM : contains
    PRODUCT ||--o{ CART_ITEM : added_to

    ORDER ||--|{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : ordered_in

    ORDER ||--o| PAYMENT : has
    ORDER ||--o| SHIPMENT : has

    CUSTOMER {
        int CustomerId PK
        string FullName
        string Email UK
        string PasswordHash
        string PhoneNumber
        datetime CreatedAt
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
        string CategoryName
        string Description
    }

    PRODUCT {
        int ProductId PK
        int CategoryId FK
        string ProductName
        string Description
        decimal Price
        int StockQuantity
    }

    CART {
        int CartId PK
        int CustomerId FK, UK
        datetime CreatedAt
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
        datetime OrderDate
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
        int OrderId FK, UK
        decimal Amount
        string PaymentMethod
        string PaymentStatus
    }

    SHIPMENT {
        int ShipmentId PK
        int OrderId FK, UK
        string TrackingNumber
        string ShipmentStatus
        datetime ShippedDate
    }
```

## 4. Relationships

1. One customer can have multiple addresses.
2. One customer can have one active cart.
3. One customer can place multiple orders.
4. One category can contain multiple products.
5. One cart can contain multiple cart items.
6. One product can appear in multiple cart items.
7. One order contains one or more order items.
8. One product can appear in multiple order items.
9. One order can have zero or one payment record in this initial design.
10. One order can have zero or one shipment.

## 5. Primary Keys and Foreign Keys

Primary keys uniquely identify records in each table.

Foreign keys establish relationships between tables.

The many-to-many relationships are resolved using:

- CART_ITEM: connects CART and PRODUCT.
- ORDER_ITEM: connects ORDER and PRODUCT.

## 6. Design Notes

- Customer email must be unique.
- Cart.CustomerId must be unique for the one-cart-per-customer design.
- OrderItem.UnitPrice stores the product price at the time of purchase.
- Payment and Shipment are optional when an order is initially created.
- Foreign keys maintain referential integrity.
