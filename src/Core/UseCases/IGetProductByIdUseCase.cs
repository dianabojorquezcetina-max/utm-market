namespace UTM_Market.Core.UseCases;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

/// <summary>
/// Use Case to retrieve a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the business logic to find a product.
    /// </summary>
    ValueTask<Product?> ExecuteAsync(int id, CancellationToken ct = default);
}
