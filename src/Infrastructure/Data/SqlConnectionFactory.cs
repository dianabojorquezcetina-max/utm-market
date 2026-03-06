namespace UTM_Market.Infrastructure.Data;

using System.Data;
using Microsoft.Data.SqlClient;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y devuelve una nueva instancia de <see cref="IDbConnection"/>.
    /// </summary>
    /// <returns>Una conexión abierta o lista para abrirse.</returns>
    IDbConnection CreateConnection();
}

/// <summary>
/// Implementación de <see cref="IDbConnectionFactory"/> para SQL Server.
/// Utiliza las capacidades de C# 14 para validación de propiedades.
/// </summary>
public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    /// <summary>
    /// Cadena de conexión configurada. Valida que no sea nula ni vacía al asignarse.
    /// </summary>
    public required string ConnectionString 
    { 
        get => field; 
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(value));
            field = value;
        }
    }

    /// <inheritdoc />
    public IDbConnection CreateConnection() => new SqlConnection(ConnectionString);
}
