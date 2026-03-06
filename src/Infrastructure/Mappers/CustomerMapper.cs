using System;
using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provee extensiones de mapeo para la entidad CustomerEntity utilizando C# 14 Extension Blocks.
/// Optimizado para Native AOT eliminando el uso de reflexión en la transformación.
/// </summary>
public static class CustomerEntityMapperExtensions
{
    extension (CustomerEntity @this)
    {
        /// <summary>
        /// Transforma una entidad de persistencia (Infrastructure) en una entidad de dominio (Core).
        /// </summary>
        /// <returns>Una instancia de <see cref="Customer"/>.</returns>
        public Customer ToDomain() => new(
            @this.ClienteId, 
            @this.NombreCompleto, 
            @this.Email, 
            @this.EsActivo, 
            @this.FechaRegistro
        );
    }
}

/// <summary>
/// Provee extensiones de mapeo para el objeto de dominio Customer utilizando C# 14 Extension Blocks.
/// </summary>
public static class CustomerDomainMapperExtensions
{
    extension (Customer @this)
    {
        /// <summary>
        /// Transforma un objeto de dominio (Core) en una entidad de persistencia (Infrastructure).
        /// </summary>
        /// <returns>Una instancia de <see cref="CustomerEntity"/>.</returns>
        public CustomerEntity ToEntity() => new(
            @this.ClienteId, 
            @this.NombreCompleto, 
            @this.Email
        )
        {
            EsActivo = @this.EsActivo,
            FechaRegistro = @this.FechaRegistro
        };
    }
}
