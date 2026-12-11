using System.Data;
using Microsoft.Data.SqlClient;
using WebProg.Api.Models;

namespace WebProg.Api.Data;

public sealed class OrderRepository(IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

    public int Create(CreateOrderRequest request)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            using var orderCommand = new SqlCommand(
                """
                INSERT INTO dbo.SalesOrders (CustomerName)
                OUTPUT INSERTED.Id
                VALUES (@CustomerName);
                """,
                connection,
                transaction);
            orderCommand.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 200)
                .Value = request.CustomerName;
            var orderId = (int)orderCommand.ExecuteScalar()!;

            foreach (var item in request.Items)
            {
                using var itemCommand = new SqlCommand(
                    """
                    INSERT INTO dbo.SalesOrderItems (OrderId, ProductId, Quantity, UnitPrice)
                    SELECT @OrderId, Id, @Quantity, Price
                    FROM dbo.Products
                    WHERE Id = @ProductId;
                    """,
                    connection,
                    transaction);
                itemCommand.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                itemCommand.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                itemCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;

                if (itemCommand.ExecuteNonQuery() != 1)
                {
                    throw new ProductUnavailableException(item.ProductId);
                }
            }

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}

public sealed class ProductUnavailableException(int productId)
    : Exception($"Product {productId} does not exist.")
{
    public int ProductId { get; } = productId;
}
