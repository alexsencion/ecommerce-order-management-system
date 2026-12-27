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
    public class UpdateProductValidatorTests
    {
        private readonly UpdateProductValidator _validator = new();

        private static UpdateProductRequest Valid() => new()
        {
            CategoryId = Guid.NewGuid(),
            Name = "Widger",
            Price = 9.99m
        };

        [Fact]
        public async Task Valid_Passes() =>
            (await _validator.ValidateAsync(Valid())).IsValid.Should().BeTrue();

        [Fact]
        public async Task EmptyName_Fails()
        {
            var req = Valid(); req.Name = "";
            (await _validator.ValidateAsync((req))).Errors.Should().Contain(e => e.PropertyName == "Name");
        }

        [Fact]
        public async Task EmptyCategory_Fails()
        {
            var req = Valid(); req.CategoryId = Guid.Empty;
            (await _validator.ValidateAsync(req)).Errors.Should().Contain(e => e.PropertyName == "CategoryId");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(1_000_000)]
        public async Task PriceOutRange_Fails(decimal price)
        {
            var req = Valid(); req.Price = price;
            (await _validator.ValidateAsync((req))).Errors.Should().Contain(e => e.PropertyName == "Price");
        }

        [Theory]
        [InlineData("/images/widget.png")]
        [InlineData("images/widget.png")]
        [InlineData("ftp:/cdn.example.com/a.png")]
        [InlineData("file:///etc/password")]
        public async Task NonHttpImageUrl_Fails(string url)
        {
            var req = Valid(); req.ImageUrl = url;
            (await _validator.ValidateAsync(req)).Errors.Should().Contain(e => e.PropertyName == "ImageUrl");
        }

        [Theory]
        [InlineData("https://cdn.example.com/a.png")]
        [InlineData("http://localhost:8000/a.png")]
        public async Task HttpImageUrl_Passes(string url)
        {
            var req = Valid(); req.ImageUrl = url;
            (await _validator.ValidateAsync(req)).IsValid.Should().BeTrue();
        }
    }
}
