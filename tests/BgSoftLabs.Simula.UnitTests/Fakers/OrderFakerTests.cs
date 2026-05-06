using BgSoftLabs.Simula.Application.Fakers;
using FluentAssertions;

namespace BgSoftLabs.Simula.UnitTests.Fakers;

public class OrderFakerTests
{
    [Theory]
    [InlineData("en-us", 5)]
    [InlineData("pt-br", 10)]
    public void Generate_ShouldReturnCorrectCount(string locale, int count)
    {
        var result = OrderFaker.Generate(count, locale);

        result.Should().HaveCount(count);
    }

    [Fact]
    public void Generate_ShouldHaveAtLeastOneItem()
    {
        var result = OrderFaker.Generate(5, "en-us");

        result.Should().AllSatisfy(o => o.Items.Should().NotBeEmpty());
    }

    [Theory]
    [InlineData("en-us", "U$")]
    [InlineData("pt-br", "R$")]
    public void Generate_ShouldFormatTotalWithCorrectCurrencySymbol(string locale, string expectedSymbol)
    {
        var result = OrderFaker.Generate(3, locale);

        result.Should().AllSatisfy(o =>
        {
            o.FormattedTotal.Should().Contain(expectedSymbol);
            o.RawTotal.Should().BeGreaterThan(0);
        });
    }
}
