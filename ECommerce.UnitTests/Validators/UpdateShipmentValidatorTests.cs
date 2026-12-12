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
    public class UpdateShipmentValidatorTests
    {
        private readonly UpdateShipmentValidator _validator = new();

        private static UpdateShipmentRequest Valid() => new()
        {
            Carrier = "UPS",
            TrackingNumber = "UPS-123456"
        };

        [Fact]
        public async Task Valid_Passes() =>
            (await _validator.ValidateAsync(Valid())).IsValid.Should().BeTrue();

        [Fact]
        public async Task EmptyCarrier_FailsWithCarrierMessage()
        {
            var req = Valid(); req.Carrier = "";

            var error = (await _validator.ValidateAsync(req)).Errors
                .Single(e => e.PropertyName == "Carrier");

            error.ErrorMessage.Should().Be("Carrier name is required.");
        }

        [Theory]
        [InlineData("ups-123")]
        [InlineData("UPS 123")]
        public async Task InvalidTrackingFormat_Fails(string tracking)
        {
            var req = Valid();
            req.TrackingNumber = tracking;
            (await _validator.ValidateAsync(req)).Errors
                .Should().Contain(e => e.PropertyName == "TrackingNumber");
        }

        [Fact]
        public async Task NotesOver500Chars_Fails()
        {
            var req = Valid();
            req.Notes = new string('a', 501);
            (await _validator.ValidateAsync(req)).Errors
                .Should().Contain(e => e.PropertyName == "Notes");
        }
    }
}
