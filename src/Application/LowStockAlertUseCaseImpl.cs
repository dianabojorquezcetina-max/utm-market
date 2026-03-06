using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

/// <summary>
/// Implementación concreta del caso de uso para alertas de bajo stock.
/// Utiliza C# 14 Primary Constructors para la inyección de dependencias.
/// </summary>
/// <param name="productRepository">Contrato de persistencia de productos.</param>
public sealed class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    /// <inheritdoc />
    public async IAsyncEnumerable<Product> ExecuteAsync(
        int threshold, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Validación de entrada: El umbral debe ser un valor no negativo.
        // Un umbral de 0 permite identificar productos totalmente agotados.
        if (threshold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), "El umbral de stock (threshold) no puede ser negativo.");
        }

        // Recuperamos el flujo de productos y filtramos según el umbral.
        // Se mantiene el streaming asíncrono para evitar buffering innecesario en memoria.
        await foreach (var product in productRepository.GetAllAsync(cancellationToken))
        {
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
