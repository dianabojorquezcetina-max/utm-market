namespace UTM_Market.Application;

using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

/// <summary>
/// Implementation of the use case to fetch all sales.
/// </summary>
public sealed class FetchAllSalesUseCaseImpl(ISaleRepository saleRepository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return saleRepository.GetAllAsync(cancellationToken);
    }
}
