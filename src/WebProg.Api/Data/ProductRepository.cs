using System.Data;
using Microsoft.Data.SqlClient;
using WebProg.Api.Models;

namespace WebProg.Api.Data;

public sealed class ProductRepository(IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

    public DataSet GetProductsDisconnected()
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            """
            SELECT Id, Name, Description, Price
            FROM dbo.Products
            ORDER BY Name, Id;
            """,
            connection);
        using var adapter = new SqlDataAdapter(command);
        var dataSet = new DataSet();
        adapter.Fill(dataSet, "Products");
        return dataSet;
    }

    public Product? GetById(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            """
            SELECT Id, Name, Description, Price
            FROM dbo.Products
            WHERE Id = @Id;
            """,
            connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();

        using var reader = command.ExecuteReader(CommandBehavior.SingleRow);
        return reader.Read() ? ReadProduct(reader) : null;
    }

    public Product Create(CreateProductRequest request)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            """
            INSERT INTO dbo.Products (Name, Description, Price)
            OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Description, INSERTED.Price
            VALUES (@Name, @Description, @Price);
            """,
            connection);
        AddProductParameters(command, request.Name, request.Description, request.Price);
        connection.Open();

        using var reader = command.ExecuteReader(CommandBehavior.SingleRow);
        reader.Read();
        return ReadProduct(reader);
    }

    public Product? Update(int id, UpdateProductRequest request)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            """
            UPDATE dbo.Products
            SET Name = @Name, Description = @Description, Price = @Price
            OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Description, INSERTED.Price
            WHERE Id = @Id;
            """,
            connection);
        AddProductParameters(command, request.Name, request.Description, request.Price);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();

        using var reader = command.ExecuteReader(CommandBehavior.SingleRow);
        return reader.Read() ? ReadProduct(reader) : null;
    }

    public bool Delete(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "DELETE FROM dbo.Products WHERE Id = @Id;",
            connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        connection.Open();
        return command.ExecuteNonQuery() == 1;
    }

    private static void AddProductParameters(
        SqlCommand command,
        string name,
        string? description,
        decimal price)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 2000).Value =
            (object?)description ?? DBNull.Value;
        var priceParameter = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParameter.Precision = 18;
        priceParameter.Scale = 2;
        priceParameter.Value = price;
    }

    private static Product ReadProduct(SqlDataReader reader) =>
        new(
            reader.GetInt32(reader.GetOrdinal("Id")),
            reader.GetString(reader.GetOrdinal("Name")),
            reader.IsDBNull(reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description")),
            reader.GetDecimal(reader.GetOrdinal("Price")));
}
