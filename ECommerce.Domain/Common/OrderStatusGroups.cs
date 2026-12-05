using ECommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Common
{
    public static class OrderStatusGroups
    {
        public static readonly IReadOnlyList<OrderStatus> SystemManaged = new[]
        {
            OrderStatus.Processing,
            OrderStatus.Shipped,
            OrderStatus.Delivered
        };

        public static bool IsSystemManaged(OrderStatus status) => SystemManaged.Contains(status);
    }
}
