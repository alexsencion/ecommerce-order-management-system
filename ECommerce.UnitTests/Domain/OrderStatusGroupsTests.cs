using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.UnitTests.Domain
{
    public class OrderStatusGroupsTests
    {
        [Fact]
        public void SystemManaged_IsExactlyProcessingShippedDelivered()
        {
            OrderStatusGroups.SystemManaged.Should().BeEquivalentTo(new[]
            {
                OrderStatus.Processing, OrderStatus.Shipped, OrderStatus.Delivered
            });
        }

        [Theory]
        [InlineData(OrderStatus.Confirmed)]
        [InlineData(OrderStatus.Packed)]
        [InlineData(OrderStatus.Cancelled)]
        public void IsSystemManaged_ManualStatuses_ReturnsFalse(OrderStatus status)
        {
            OrderStatusGroups.IsSystemManaged(status).Should().BeFalse();
        }
    }
}
