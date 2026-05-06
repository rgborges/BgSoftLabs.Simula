using BgSoftLabs.Simula.Application.Helpers;
using FluentAssertions;
using System.Globalization;

namespace BgSoftLabs.Simula.UnitTests.Helpers;

public class LocaleHelperTests
{
    [Theory]
    [InlineData("en-us", "en")]
    [InlineData("pt-br", "pt_BR")]
    [InlineData("es-es", "es")]
    [InlineData("UNKNOWN", "en")]
    public void ResolveBogusLocale_ShouldMapCorrectly(string locale, string expectedBogusLocale)
    {
        var result = LocaleHelper.ResolveBogusLocale(locale);

        result.Should().Be(expectedBogusLocale);
    }

    [Theory]
    [InlineData("en-us", "en-US")]
    [InlineData("pt-br", "pt-BR")]
    [InlineData("es-es", "es-ES")]
    public void ResolveCulture_ShouldMapToCorrectCultureInfo(string locale, string expectedCultureName)
    {
        var culture = LocaleHelper.ResolveCulture(locale);

        culture.Name.Should().Be(expectedCultureName);
    }

    [Theory]
    [InlineData("en-us", "U$")]
    [InlineData("pt-br", "R$")]
    [InlineData("es-es", "€")]
    public void ResolveCurrencySymbol_ShouldReturnCorrectSymbol(string locale, string expectedSymbol)
    {
        var result = LocaleHelper.ResolveCurrencySymbol(locale);

        result.Should().Be(expectedSymbol);
    }

    [Theory]
    [InlineData("en-us", true)]
    [InlineData("pt-br", true)]
    [InlineData("es-es", true)]
    [InlineData("fr-fr", false)]
    [InlineData("", false)]
    public void IsSupported_ShouldReturnCorrectResult(string locale, bool expected)
    {
        var result = LocaleHelper.IsSupported(locale);

        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("en-us", 12.90, "U$", "12.90")]
    [InlineData("pt-br", 12.90, "R$", "12,90")]
    public void FormatPrice_ShouldFormatCorrectly(string locale, double amount, string expectedSymbol, string expectedNumber)
    {
        var result = LocaleHelper.FormatPrice((decimal)amount, locale);

        result.Should().Contain(expectedSymbol);
        result.Should().Contain(expectedNumber);
    }
}
