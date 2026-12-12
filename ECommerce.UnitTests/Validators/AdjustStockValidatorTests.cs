using ECommerce.Application.DTOs.Request;
using ECommerce.Application.Validators;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.UnitTests.Validators
{
    public class AdjustStockValidatorTests
    {
        private readonly AdjustStockValidator _validator = new();

        [Theory]
        [InlineData(5)]
        [InlineData(-5)]
        public async Task NonZeroQuantityWithReason_Passes(int quantity) =>
            (await _validator.ValidateAsync(new AdjustStockRequest
            { Quantity = quantity, Reason = "Cycle count"})).IsValid.Should().BeTrue();

        [Fact]
        public async Task ZeroQuantity_Fails() =>
            (await _validator.ValidateAsync(new AdjustStockRequest { Quantity = 0, Reason = "x" }))
                .Errors.Should().Contain(e => e.PropertyName == "Quantity");

        [Fact]
        public async Task MissingReason_Fails() =>
            (await _validator.ValidateAsync(new AdjustStockRequest { Quantity = 1, Reason = "" }))
                .Errors.Should().Contain(e => e.PropertyName == "Reason");

        [Fact]
        public async Task ReasonOver500Chars_Fails() =>
            (await _validator.ValidateAsync(new AdjustStockRequest 
                { Quantity = 1, Reason = new string('a', 501) }))
                .Errors.Should().Contain(e => e.PropertyName == "Reason");
    }
}
