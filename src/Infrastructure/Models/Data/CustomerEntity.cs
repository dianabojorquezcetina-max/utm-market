using System;

namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla 'Clientes' definida en 03_create_structure_customer.sql.
/// Optimizado para Native AOT y recortes (Trimming) agresivos en .NET 10.
/// </summary>
/// <param name="clienteId">Identificador único (ClienteID).</param>
/// <param name="nombreCompleto">Nombre completo del cliente.</param>
/// <param name="email">Correo electrónico único.</param>
public partial class CustomerEntity(int clienteId, string nombreCompleto, string email)
{
    /// <summary>
    /// ID Autonumérico (Primary Key).
    /// </summary>
    public int ClienteId { get; } = clienteId;

    /// <summary>
    /// Nombre completo del cliente (NVARCHAR(150)).
    /// </summary>
    public string NombreCompleto { get; set; } = nombreCompleto;

    /// <summary>
    /// Correo electrónico (VARCHAR(100)).
    /// Réplica de la restricción CHECK de SQL: [Email] LIKE '%_@_%._%'
    /// </summary>
    public string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@') || !value.Contains('.'))
            {
                throw new ArgumentException("El Email no cumple con la restricción CK_Clientes_Email_Formato.", nameof(value));
            }
            field = value;
        }
    } = email;

    /// <summary>
    /// Estado del cliente (BIT DEFAULT 1).
    /// </summary>
    public bool EsActivo { get; set; } = true;

    /// <summary>
    /// Fecha de alta (DATETIME DEFAULT GETDATE()).
    /// </summary>
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
