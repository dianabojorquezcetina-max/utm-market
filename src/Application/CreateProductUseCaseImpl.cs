namespace UTM_Market.Application;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to create a new product.
/// </summary>
public sealed class CreateProductUseCaseImpl(IProductRepository productRepository) : ICreateProductUseCase
{
    public async ValueTask<int> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Product name cannot be empty.", nameof(product));

        if (string.IsNullOrWhiteSpace(product.SKU))
            throw new ArgumentException("Product SKU cannot be empty.", nameof(product));

        if (product.Price < 0)
            throw new ArgumentException("Product price cannot be negative.", nameof(product));

        return await productRepository.AddAsync(product, ct);
    }
}
