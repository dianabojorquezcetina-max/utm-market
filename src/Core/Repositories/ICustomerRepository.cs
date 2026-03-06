using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the persistence contract for the Customer domain entity.
/// Optimized for Native AOT and high-performance data streaming.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Retrieves a customer by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Customer"/> if found; otherwise, null.</returns>
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a customer by their unique email address.
    /// Precondition: The email must be in a valid format.
    /// </summary>
    /// <param name="email">The email address to search for.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Customer"/> if found; otherwise, null.</returns>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Streams all registered customers from the data source.
    /// Optimized for Native AOT by avoiding memory buffering through IAsyncEnumerable.
    /// </summary>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>An asynchronous stream of <see cref="Customer"/> entities.</returns>
    IAsyncEnumerable<Customer> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new customer in the system.
    /// </summary>
    /// <param name="customer">The domain entity to register.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>The persisted <see cref="Customer"/> with its generated identity.</returns>
    Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the activation status of an existing customer.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <param name="isActive">The new status to apply.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    Task UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);
}
