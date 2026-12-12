using ECommerce.Application.DTOs.Request;
using ECommerce.Application.Validators;
using ECommerce.Domain.Enums;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.UnitTests.Validators
{
    public class UpdateOrderStatusValidatorTests
    {
        private readonly UpdateOrderStatusValidator _validator = new();

        [Theory]
        [InlineData(OrderStatus.Confirmed)]
        [InlineData(OrderStatus.Packed)]
        [InlineData(OrderStatus.Cancelled)]
        public async Task ManualStatuses_Pass(OrderStatus status) =>
            (await _validator.ValidateAsync(new UpdateOrderStatusRequest { NewStatus = status }))
                .IsValid.Should().BeTrue();

        [Fact]
        public async Task Pending_Fails() =>
            (await _validator.ValidateAsync(new UpdateOrderStatusRequest
            { NewStatus = OrderStatus.Pending })).IsValid.Should().BeFalse();

        [Fact]
        public async Task UndefinedEnumValue_Fails() =>
            (await _validator.ValidateAsync(new UpdateOrderStatusRequest
            { NewStatus = (OrderStatus)999 })).IsValid.Should().BeFalse();

    }
}
