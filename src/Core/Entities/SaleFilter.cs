using System;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Entities;

/// <summary>
/// Criteria for searching and filtering sales.
/// Utilizes C# 14 Primary Constructors and 'field' keyword for modern property management.
/// </summary>
/// <param name="startDate">The beginning of the date range.</param>
/// <param name="endDate">The end of the date range.</param>
public record SaleFilter(DateTime? startDate = null, DateTime? endDate = null)
{
    public string? Folio { get; init; }
    public SaleStatus? Status { get; init; }

    /// <summary>
    /// Beginning of the range. Defaults to null.
    /// </summary>
    public DateTime? StartDate { get; init; } = startDate;

    /// <summary>
    /// End of the range. Validates that it cannot be earlier than StartDate.
    /// </summary>
    public DateTime? EndDate 
    { 
        get => field; 
        init
        {
            if (value.HasValue && StartDate.HasValue && value < StartDate)
            {
                throw new ArgumentException("EndDate cannot be earlier than StartDate.");
            }
            field = value;
        }
    } = endDate;
}
