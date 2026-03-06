namespace UTM_Market.Application;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to get a product by its ID.
/// </summary>
public sealed class GetProductByIdUseCaseImpl(IProductRepository productRepository) : IGetProductByIdUseCase
{
    public async ValueTask<Product?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) return null;
        return await productRepository.GetByIdAsync(id, ct);
    }
}
