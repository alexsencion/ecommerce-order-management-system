using ECommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Queries
{
    public record OrderSearchCriteria(
        Guid? CustomerId,
        OrderStatus? Status,
        DateTime? CreatedFromUtc,
        DateTime? CreatedToUtcExclusive,
        int Page,
        int PageSize);

    public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
}
