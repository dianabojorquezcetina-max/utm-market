namespace UTM_Market.Infrastructure.Repositories;

using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Data;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Implementación concreta del repositorio de productos para SQL Server.
/// Diseñada para Native AOT mediante mapeo manual con SqlDataReader.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    /// <inheritdoc />
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto;";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id;";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1";
        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql += " AND Nombre LIKE @name";
            command.Parameters.AddWithValue("@name", $"%{filter.Name}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql += " AND SKU = @sku";
            command.Parameters.AddWithValue("@sku", filter.SKU);
        }

        if (filter.MinPrice.HasValue)
        {
            sql += " AND Precio >= @minPrice";
            command.Parameters.AddWithValue("@minPrice", filter.MinPrice.Value);
        }

        command.CommandText = sql;
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    /// <inheritdoc />
    public async Task<int> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock) 
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            UPDATE Producto 
            SET Nombre = @nombre, Marca = @marca, Precio = @precio, Stock = @stock 
            WHERE ProductoID = @id;";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        return affected > 0;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id;";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", productId);
        command.Parameters.AddWithValue("@stock", newStock);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        return affected > 0;
    }

    /// <summary>
    /// Mapeo manual de SqlDataReader a ProductoEntity para evitar reflexión AOT.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        var productoID = reader.GetInt32(0);
        var sku = reader.GetString(2);
        
        return new ProductoEntity(productoID, sku)
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
