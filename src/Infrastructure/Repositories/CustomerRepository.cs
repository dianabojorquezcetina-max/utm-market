using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Data;
using UTM_Market.Infrastructure.Models.Data;
using UTM_Market.Infrastructure.Mappers;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// Implementación de alto rendimiento para el repositorio de clientes.
/// Diseñado para cumplir con los estándares de Native AOT en .NET 10.
/// </summary>
/// <param name="connectionFactory">Fábrica de conexiones inyectada mediante Primary Constructor.</param>
public sealed class CustomerRepository(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    /// <inheritdoc />
    public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo, FechaRegistro FROM Clientes WHERE ClienteID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    /// <inheritdoc />
    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo, FechaRegistro FROM Clientes WHERE Email = @email";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@email", SqlDbType.VarChar, 100) { Value = email });

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<Customer> GetAllAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo, FechaRegistro FROM Clientes";
        using var command = new SqlCommand(sql, connection);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        // Obtenemos ordinales una sola vez fuera del bucle para máxima eficiencia.
        int idPos = reader.GetOrdinal("ClienteID");
        int namePos = reader.GetOrdinal("NombreCompleto");
        int emailPos = reader.GetOrdinal("Email");
        int activePos = reader.GetOrdinal("EsActivo");
        int datePos = reader.GetOrdinal("FechaRegistro");

        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = new CustomerEntity(
                reader.GetInt32(idPos),
                reader.GetString(namePos),
                reader.GetString(emailPos)
            )
            {
                EsActivo = reader.GetBoolean(activePos),
                FechaRegistro = reader.GetDateTime(datePos)
            };

            yield return entity.ToDomain();
        }
    }

    /// <inheritdoc />
    public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO Clientes (NombreCompleto, Email, EsActivo, FechaRegistro)
            OUTPUT INSERTED.ClienteID
            VALUES (@Nombre, @Email, @EsActivo, @FechaRegistro)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@Nombre", SqlDbType.NVarChar, 150) { Value = customer.NombreCompleto });
        command.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = customer.Email });
        command.Parameters.Add(new SqlParameter("@EsActivo", SqlDbType.Bit) { Value = customer.EsActivo });
        command.Parameters.Add(new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value = customer.FechaRegistro });

        var id = (int)await command.ExecuteScalarAsync(cancellationToken);
        
        return new Customer(
            id, 
            customer.NombreCompleto, 
            customer.Email, 
            customer.EsActivo, 
            customer.FechaRegistro
        );
    }

    /// <inheritdoc />
    public async Task UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "UPDATE Clientes SET EsActivo = @esActivo WHERE ClienteID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int) { Value = id });
        command.Parameters.Add(new SqlParameter("@esActivo", SqlDbType.Bit) { Value = isActive });

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Mapeo manual optimizado para operaciones de un solo registro.
    /// </summary>
    private static CustomerEntity MapFromReader(SqlDataReader reader)
    {
        return new CustomerEntity(
            reader.GetInt32(reader.GetOrdinal("ClienteID")),
            reader.GetString(reader.GetOrdinal("NombreCompleto")),
            reader.GetString(reader.GetOrdinal("Email"))
        )
        {
            EsActivo = reader.GetBoolean(reader.GetOrdinal("EsActivo")),
            FechaRegistro = reader.GetDateTime(reader.GetOrdinal("FechaRegistro"))
        };
    }
}
