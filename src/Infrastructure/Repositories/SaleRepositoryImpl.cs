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
/// Concretely implements the sale repository for SQL Server.
/// Designed for Native AOT using manual mapping with SqlDataReader to avoid N+1 queries.
/// </summary>
public sealed class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    /// <inheritdoc />
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        // Fetch all sales and their details in a single query using a JOIN
        const string sql = @"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                   dv.DetalleID, dv.VentaID as DetalleVentaID, dv.ProductoID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle
            FROM Venta v
            LEFT JOIN DetalleVenta dv ON v.VentaID = dv.VentaID
            ORDER BY v.VentaID;";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        Sale? currentSale = null;
        var currentDetails = new List<DetalleVentaEntity>();

        while (await reader.ReadAsync(cancellationToken))
        {
            var ventaID = reader.GetInt32(0);

            if (currentSale != null && currentSale.SaleID != ventaID)
            {
                yield return currentSale;
                currentDetails.Clear();
                currentSale = null;
            }

            if (currentSale == null)
            {
                var ventaEntity = MapVentaFromReader(reader);
                currentSale = ventaEntity.ToDomain(Enumerable.Empty<DetalleVentaEntity>());
            }

            if (!reader.IsDBNull(6)) // If there's a detail
            {
                var detailEntity = MapDetalleFromReader(reader, 6);
                currentSale.LoadDetail(detailEntity.ToDomain());
            }
        }

        if (currentSale != null)
        {
            yield return currentSale;
        }
    }

    /// <inheritdoc />
    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus 
            FROM Venta WHERE VentaID = @id;
            SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle 
            FROM DetalleVenta WHERE VentaID = @id;";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        if (!await reader.ReadAsync(cancellationToken)) return null;

        var ventaEntity = MapVentaFromReader(reader);
        
        await reader.NextResultAsync(cancellationToken);
        
        var details = new List<DetalleVentaEntity>();
        while (await reader.ReadAsync(cancellationToken))
        {
            details.Add(MapDetalleFromReader(reader, 0));
        }

        return ventaEntity.ToDomain(details);
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sql = @"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                   dv.DetalleID, dv.VentaID as DetalleVentaID, dv.ProductoID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle
            FROM Venta v
            LEFT JOIN DetalleVenta dv ON v.VentaID = dv.VentaID
            WHERE 1=1";

        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sql += " AND v.Folio = @folio";
            command.Parameters.AddWithValue("@folio", filter.Folio);
        }

        if (filter.Status.HasValue)
        {
            sql += " AND v.Estatus = @status";
            command.Parameters.AddWithValue("@status", (byte)filter.Status.Value);
        }

        if (filter.StartDate.HasValue)
        {
            sql += " AND v.FechaVenta >= @start";
            command.Parameters.AddWithValue("@start", filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            sql += " AND v.FechaVenta <= @end";
            command.Parameters.AddWithValue("@end", filter.EndDate.Value);
        }

        sql += " ORDER BY v.VentaID;";
        command.CommandText = sql;

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        Sale? currentSale = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            var ventaID = reader.GetInt32(0);

            if (currentSale != null && currentSale.SaleID != ventaID)
            {
                yield return currentSale;
                currentSale = null;
            }

            if (currentSale == null)
            {
                var ventaEntity = MapVentaFromReader(reader);
                currentSale = ventaEntity.ToDomain(Enumerable.Empty<DetalleVentaEntity>());
            }

            if (!reader.IsDBNull(6))
            {
                var detailEntity = MapDetalleFromReader(reader, 6);
                currentSale.LoadDetail(detailEntity.ToDomain());
            }
        }

        if (currentSale != null)
        {
            yield return currentSale;
        }
    }

    /// <inheritdoc />
    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenta = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@folio, @fecha, @articulos, @total, @estatus);
                SELECT SCOPE_IDENTITY();";

            using var cmdVenta = new SqlCommand(sqlVenta, connection, transaction);
            var ventaEntity = sale.ToEntity();
            cmdVenta.Parameters.AddWithValue("@folio", ventaEntity.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", ventaEntity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@articulos", ventaEntity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@total", ventaEntity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", ventaEntity.Estatus);

            var newVentaID = Convert.ToInt32(await cmdVenta.ExecuteScalarAsync(cancellationToken));

            foreach (var detail in sale.Details)
            {
                const string sqlDetail = @"
                    INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                    VALUES (@ventaID, @productoID, @precio, @cantidad, @total);";
                
                using var cmdDetail = new SqlCommand(sqlDetail, connection, transaction);
                var detailEntity = detail.ToEntity(newVentaID);
                cmdDetail.Parameters.AddWithValue("@ventaID", newVentaID);
                cmdDetail.Parameters.AddWithValue("@productoID", detailEntity.ProductoID);
                cmdDetail.Parameters.AddWithValue("@precio", detailEntity.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@cantidad", detailEntity.Cantidad);
                cmdDetail.Parameters.AddWithValue("@total", detailEntity.TotalDetalle);

                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Return updated sale with ID
            return await GetByIdAsync(newVentaID, cancellationToken) ?? sale;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenta = @"
                UPDATE Venta 
                SET TotalArticulos = @articulos, TotalVenta = @total, Estatus = @estatus 
                WHERE VentaID = @id;";

            using var cmdVenta = new SqlCommand(sqlVenta, connection, transaction);
            var ventaEntity = sale.ToEntity();
            cmdVenta.Parameters.AddWithValue("@id", ventaEntity.VentaID);
            cmdVenta.Parameters.AddWithValue("@articulos", ventaEntity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@total", ventaEntity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", ventaEntity.Estatus);

            await cmdVenta.ExecuteNonQueryAsync(cancellationToken);

            // For simplicity, we delete and re-insert details
            // In a real scenario, we might want to reconcile
            const string sqlDeleteDetails = "DELETE FROM DetalleVenta WHERE VentaID = @id;";
            using var cmdDelete = new SqlCommand(sqlDeleteDetails, connection, transaction);
            cmdDelete.Parameters.AddWithValue("@id", sale.SaleID);
            await cmdDelete.ExecuteNonQueryAsync(cancellationToken);

            foreach (var detail in sale.Details)
            {
                const string sqlDetail = @"
                    INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                    VALUES (@ventaID, @productoID, @precio, @cantidad, @total);";
                
                using var cmdDetail = new SqlCommand(sqlDetail, connection, transaction);
                var detailEntity = detail.ToEntity(sale.SaleID);
                cmdDetail.Parameters.AddWithValue("@ventaID", sale.SaleID);
                cmdDetail.Parameters.AddWithValue("@productoID", detailEntity.ProductoID);
                cmdDetail.Parameters.AddWithValue("@precio", detailEntity.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@cantidad", detailEntity.Cantidad);
                cmdDetail.Parameters.AddWithValue("@total", detailEntity.TotalDetalle);

                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }
    }

    private static VentaEntity MapVentaFromReader(SqlDataReader reader)
    {
        return new VentaEntity(reader.GetInt32(0), reader.GetString(1))
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
    }

    private static DetalleVentaEntity MapDetalleFromReader(SqlDataReader reader, int startIndex)
    {
        return new DetalleVentaEntity(reader.GetInt32(startIndex), reader.GetInt32(startIndex + 1), reader.GetInt32(startIndex + 2))
        {
            PrecioUnitario = reader.GetDecimal(startIndex + 3),
            Cantidad = reader.GetInt32(startIndex + 4),
            TotalDetalle = reader.GetDecimal(startIndex + 5)
        };
    }
}
