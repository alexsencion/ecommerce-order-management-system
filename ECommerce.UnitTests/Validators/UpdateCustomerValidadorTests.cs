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
    public class UpdateCustomerValidadorTests
    {
        private readonly UpdateCustomerValidator _validator = new();

        private static UpdateCustomerRequest Valid() => new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Phone = "+18095551234"
        };

        [Fact]
        public async Task Valid_Passes() =>
            (await _validator.ValidateAsync(Valid())).IsValid.Should().BeTrue();

        [Theory]
        [InlineData("FirstName")]
        [InlineData("LastName")]
        public async Task EmptyName_Fails(string property)
        {
            var req = Valid();
            if (property == "FirstName") req.FirstName = ""; else req.LastName = "";

            var result = await _validator.ValidateAsync(req);

            result.Errors.Should().Contain(e => e.PropertyName == property);
        }

        [Fact]
        public async Task NonE164Phone_Fails()
        {
            var req = Valid();
            req.Phone = "809-555-1234";
            (await _validator.ValidateAsync(req)).Errors
                .Should().Contain(e => e.PropertyName == "Phone");
        }

        [Fact]
        public async Task NoPhone_Passes()
        {
            var req = Valid();
            req.Phone = null;
            (await _validator.ValidateAsync(req)).IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task AddressWithMissingStreet_Fails()
        {
            var req = Valid();
            req.Address = new AddressRequest { City = "SD", ZipCode = "10101", Country = "DO" };

            (await _validator.ValidateAsync(req)).Errors
                .Should().Contain(e => e.PropertyName == "Address.Street");
        }
    }
}
