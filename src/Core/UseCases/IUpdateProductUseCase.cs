namespace UTM_Market.Core.UseCases;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

/// <summary>
/// Use Case to update commercial information of an existing product.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the business logic to update a product.
    /// </summary>
    ValueTask<bool> ExecuteAsync(Product product, CancellationToken ct = default);
}
