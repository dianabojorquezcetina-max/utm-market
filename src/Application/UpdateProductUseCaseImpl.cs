namespace UTM_Market.Application;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to update a product.
/// </summary>
public sealed class UpdateProductUseCaseImpl(IProductRepository productRepository) : IUpdateProductUseCase
{
    public async ValueTask<bool> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        
        if (product.ProductID <= 0)
            throw new ArgumentException("Invalid product ID for update.", nameof(product));

        return await productRepository.UpdateAsync(product, ct);
    }
}
