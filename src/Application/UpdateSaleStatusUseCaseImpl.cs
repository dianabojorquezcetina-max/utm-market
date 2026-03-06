namespace UTM_Market.Application;

using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to update only the status of a sale.
/// </summary>
public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository saleRepository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int id, SaleStatus newStatus, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return false;

        var sale = await saleRepository.GetByIdAsync(id, cancellationToken);
        if (sale == null) return false;

        sale.Status = newStatus;
        return await saleRepository.UpdateAsync(sale, cancellationToken);
    }
}
