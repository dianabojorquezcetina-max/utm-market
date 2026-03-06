namespace UTM_Market.Application;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to orchestrate the creation of a new sale.
/// Includes domain validation such as checking if items exist and stock is sufficient.
/// </summary>
public sealed class CreateSaleUseCaseImpl(
    ISaleRepository saleRepository, 
    IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        if (sale.Details.Count == 0)
            throw new InvalidOperationException("Cannot create a sale without details.");

        // Business Logic: Validate stock for each item before proceeding
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.ProductID, cancellationToken)
                ?? throw new KeyNotFoundException($"Product with ID {detail.ProductID} not found.");

            if (product.Stock < detail.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Available: {product.Stock}, Requested: {detail.Quantity}");
        }

        // Persist the sale
        var createdSale = await saleRepository.AddAsync(sale, cancellationToken);

        // Update stock for each product sold
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.ProductID, cancellationToken);
            if (product != null)
            {
                await productRepository.UpdateStockAsync(product.ProductID, product.Stock - detail.Quantity, cancellationToken);
            }
        }

        return createdSale;
    }
}
