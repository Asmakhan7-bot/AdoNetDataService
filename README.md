# ADO.NET Data Service Web API

A small ASP.NET Core Web API demonstrating parameterized ADO.NET CRUD, disconnected reads with `SqlDataAdapter`/`DataSet`, transaction-safe multi-table writes, and in-memory caching.

## Requirements

- .NET 8 SDK
- SQL Server (local SQL Server, Azure SQL, or a compatible SQL Server instance)

## Configure and run

1. Create a database named `WebProg` and run [`database/schema.sql`](database/schema.sql).
2. Set the `ConnectionStrings:Default` value in `src/WebProg.Api/appsettings.json`, or override it with the `ConnectionStrings__Default` environment variable. Do not commit production credentials.
3. Configure the product-list cache TTL with `Caching__ProductListExpirationSeconds` (default: 60 seconds; accepted range: 1-3600).
4. Run:

   ```sh
   dotnet run --project src/WebProg.Api
   ```

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/products` | Returns the product catalog as JSON; loaded through a disconnected `DataSet` and cached in memory. |
| `GET` | `/api/products/{id}` | Returns one product. |
| `POST` | `/api/products` | Creates a product. |
| `PUT` | `/api/products/{id}` | Updates a product. |
| `DELETE` | `/api/products/{id}` | Deletes a product. |
| `POST` | `/api/orders` | Creates an order and its line items in one SQL transaction. |

Example order body:

```json
{
  "customerName": "Ada Lovelace",
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 2, "quantity": 1 }
  ]
}
```

The order insert and each item insert share a transaction. If a requested product is missing or any insert fails, the transaction is rolled back. Product create, update, and delete operations invalidate the cached catalog.
