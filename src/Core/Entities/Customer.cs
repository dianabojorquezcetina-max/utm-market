using System;

namespace UTM_Market.Core.Entities;

/// <summary>
/// Entidad de Dominio Pura que representa a un Cliente en el sistema UTM_Market.
/// Diseñada para ser inmutable y seguir principios de DDD y Native AOT.
/// </summary>
/// <param name="clienteId">Identificador único del cliente.</param>
/// <param name="nombreCompleto">Nombre completo del cliente.</param>
/// <param name="email">Dirección de correo electrónico única.</param>
/// <param name="esActivo">Indica si el cliente puede realizar operaciones.</param>
/// <param name="fechaRegistro">Fecha y hora de registro inicial.</param>
public class Customer(
    int clienteId, 
    string nombreCompleto, 
    string email, 
    bool esActivo = true, 
    DateTime? fechaRegistro = null)
{
    /// <summary>
    /// Identificador único (Primary Key).
    /// </summary>
    public int ClienteId { get; init; } = clienteId;

    /// <summary>
    /// Nombre completo del cliente para fines de facturación y contacto.
    /// </summary>
    public string NombreCompleto { get; set; } = nombreCompleto;

    /// <summary>
    /// Correo electrónico validado. Utiliza 'field' de C# 14 para validación en setter.
    /// </summary>
    public string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@') || !value.Contains('.'))
            {
                throw new ArgumentException("El formato del email no es válido para el dominio UTM_Market.", nameof(value));
            }
            field = value;
        }
    } = email;

    /// <summary>
    /// Estado actual del cliente para lógica de lealtad y permisos.
    /// </summary>
    public bool EsActivo { get; set; } = esActivo;

    /// <summary>
    /// Fecha de alta en el sistema.
    /// </summary>
    public DateTime FechaRegistro { get; init; } = fechaRegistro ?? DateTime.Now;

    /// <summary>
    /// Propiedad calculada que determina si el cliente es apto para promociones.
    /// </summary>
    public bool EsElegiblePromociones => EsActivo && (DateTime.Now - FechaRegistro).TotalDays > 30;
}
