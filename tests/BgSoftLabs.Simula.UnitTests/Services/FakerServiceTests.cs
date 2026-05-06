using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Services;
using FluentAssertions;

namespace BgSoftLabs.Simula.UnitTests.Services;

public class FakerServiceTests
{
    private readonly FakerService _service = new();

    [Fact]
    public void GenerateUsers_ShouldReturnCorrectCount()
    {
        var request = new GenerateRequest { GenerateRecords = 10, Locale = "en-us" };

        var result = _service.GenerateUsers(request);

        result.TotalGenerated.Should().Be(10);
        result.Data.Should().HaveCount(10);
        result.EntityType.Should().Be("users");
        result.Locale.Should().Be("en-us");
    }

    [Fact]
    public void GenerateBooks_ShouldReturnCorrectCount()
    {
        var request = new GenerateRequest { GenerateRecords = 5, Locale = "pt-br" };

        var result = _service.GenerateBooks(request);

        result.TotalGenerated.Should().Be(5);
        result.Data.Should().HaveCount(5);
        result.EntityType.Should().Be("books");
        result.Locale.Should().Be("pt-br");
    }

    [Fact]
    public void GenerateProducts_ShouldReturnCorrectCount()
    {
        var request = new GenerateRequest { GenerateRecords = 8, Locale = "es-es" };

        var result = _service.GenerateProducts(request);

        result.TotalGenerated.Should().Be(8);
        result.Data.Should().HaveCount(8);
        result.EntityType.Should().Be("products");
    }

    [Fact]
    public void GenerateOrders_ShouldReturnCorrectCount()
    {
        var request = new GenerateRequest { GenerateRecords = 3, Locale = "en-us" };

        var result = _service.GenerateOrders(request);

        result.TotalGenerated.Should().Be(3);
        result.Data.Should().HaveCount(3);
        result.EntityType.Should().Be("orders");
    }

    [Fact]
    public void GenerateUsers_WithUnsupportedLocale_ShouldDefaultToEnUs()
    {
        var request = new GenerateRequest { GenerateRecords = 2, Locale = "fr-fr" };

        var result = _service.GenerateUsers(request);

        result.Locale.Should().Be("en-us");
        result.TotalGenerated.Should().Be(2);
    }
}
