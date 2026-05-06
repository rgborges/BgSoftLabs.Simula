using BgSoftLabs.Simula.Application.Fakers;
using FluentAssertions;

namespace BgSoftLabs.Simula.UnitTests.Fakers;

public class ProductFakerTests
{
    [Theory]
    [InlineData("en-us", 10)]
    [InlineData("pt-br", 20)]
    public void Generate_ShouldReturnCorrectCount(string locale, int count)
    {
        var result = ProductFaker.Generate(count, locale);

        result.Should().HaveCount(count);
    }

    [Fact]
    public void Generate_ShouldPopulateRequiredFields()
    {
        var result = ProductFaker.Generate(3, "en-us");

        foreach (var product in result)
        {
            product.Id.Should().NotBeEmpty();
            product.Name.Should().NotBeNullOrWhiteSpace();
            product.Category.Should().NotBeNullOrWhiteSpace();
            product.Sku.Should().NotBeNullOrWhiteSpace();
            product.RawPrice.Should().BeGreaterThan(0);
            product.Stock.Should().BeGreaterThanOrEqualTo(0);
            product.Rating.Should().BeInRange(1.0, 5.0);
        }
    }
}
