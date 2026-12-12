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
    public class UpdateCategoryValidatorTests
    {
        private readonly UpdateCategoryValidator _validator = new();

        [Fact]
        public async Task Valid_Passes() =>
            (await _validator.ValidateAsync(new UpdateCategoryRequest
            { Name = "Audio", Slug = "audio-gear" })).IsValid.Should().BeTrue();

        [Theory]
        [InlineData("Audio")]
        [InlineData("audio gear")]
        [InlineData("audio_gear")]
        public async Task InvalidSlug_Fails(string slug)
        {
            var result = await _validator.ValidateAsync(
                new UpdateCategoryRequest { Name = "Audio", Slug = slug });
            result.Errors.Should().Contain(e => e.PropertyName == "Slug");
        }

        [Fact]
        public async Task EmptyName_Fails()
        {
            var result = await _validator.ValidateAsync(
                new UpdateCategoryRequest { Name = "", Slug = "audio" });
            result.Errors.Should().Contain(e => e.PropertyName == "Name");
        }
    }
}
