namespace UTM_Market.Core.UseCases;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

/// <summary>
/// Use Case to register a new product in the catalog.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the business logic to create a product.
    /// </summary>
    ValueTask<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
