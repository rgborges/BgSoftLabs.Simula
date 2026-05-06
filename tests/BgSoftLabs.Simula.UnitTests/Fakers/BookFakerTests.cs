using BgSoftLabs.Simula.Application.Fakers;
using FluentAssertions;

namespace BgSoftLabs.Simula.UnitTests.Fakers;

public class BookFakerTests
{
    [Theory]
    [InlineData("en-us", 10)]
    [InlineData("pt-br", 20)]
    [InlineData("es-es", 15)]
    public void Generate_ShouldReturnCorrectCount(string locale, int count)
    {
        var result = BookFaker.Generate(count, locale);

        result.Should().HaveCount(count);
    }

    [Theory]
    [InlineData("en-us", "U$")]
    [InlineData("pt-br", "R$")]
    [InlineData("es-es", "€")]
    public void Generate_ShouldFormatPriceWithCorrectCurrencySymbol(string locale, string expectedSymbol)
    {
        var result = BookFaker.Generate(5, locale);

        result.Should().AllSatisfy(b =>
        {
            b.FormattedPrice.Should().Contain(expectedSymbol);
            b.RawPrice.Should().BeGreaterThan(0);
        });
    }

    [Fact]
    public void Generate_ShouldPopulateRequiredFields()
    {
        var result = BookFaker.Generate(5, "en-us");

        foreach (var book in result)
        {
            book.Id.Should().NotBeEmpty();
            book.Title.Should().NotBeNullOrWhiteSpace();
            book.Author.Should().NotBeNullOrWhiteSpace();
            book.Isbn.Should().NotBeNullOrWhiteSpace();
            book.Genre.Should().NotBeNullOrWhiteSpace();
            book.Pages.Should().BeGreaterThan(0);
        }
    }
}
