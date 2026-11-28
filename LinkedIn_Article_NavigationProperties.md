# Navigation Properties in EF Core: Stop Writing JOINs by Hand

If you have ever written a SQL JOIN just to answer "which products are in this order?", Entity Framework Core has a shorter way: **navigation properties**.

## What is a navigation property?

A navigation property is a property on an entity that points to **another entity** (or a collection of them). It is how EF Core models a relationship in C# code, the same way a foreign key models it in the database.

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }

    public int CategoryId { get; set; }          // foreign key
    public Category Category { get; set; }       // reference navigation (the "one" side)
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    public ICollection<Product> Products { get; set; }   // collection navigation (the "many" side)
}
```

`CategoryId` is the **foreign key** (what the database stores). `Category` and `Products` are the **navigation properties** (how you move between objects in code).

## Two kinds

- **Reference navigation**: points to a single entity (`product.Category`).
- **Collection navigation**: points to many entities (`category.Products`).

## Many-to-many with a join entity

When a relationship needs extra data, like the quantity of a product in an order, you model the join table as its own entity:

```csharp
public class OrderDetail
{
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
}
```

`Order` and `Product` each hold a collection of `OrderDetail`, and the composite key `(OrderId, ProductId)` is configured in the Fluent API.

## Why they matter

1. **Readable queries.** Navigate with dots instead of JOINs.
2. **Load related data on demand.** `Include()` and `ThenInclude()` fetch related rows in the same query.
3. **Save whole object graphs.** Build an order with its customer and details in memory, call `SaveChanges()`, and EF Core inserts everything in the right order with the right keys.

```csharp
var orders = db.Orders
    .Include(o => o.Customer)
    .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
    .ToList();
```

## A common pitfall

Navigation properties are **not loaded automatically**. If you forget `Include()` (and lazy loading is off), they are `null` or empty. That is the first thing to check when related data "disappears".

I applied this in three small systems: an e-commerce store, a library, and a health care clinic. Each one maps one-to-many and many-to-many relationships with navigation properties.

What was the first bug a missing `Include()` caused you? 👇

#dotnet #csharp #EntityFrameworkCore #EFCore #SoftwareEngineering
