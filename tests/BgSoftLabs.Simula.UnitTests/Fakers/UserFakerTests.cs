using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Fakers;
using FluentAssertions;

namespace BgSoftLabs.Simula.UnitTests.Fakers;

public class UserFakerTests
{
    [Theory]
    [InlineData("en-us", 10)]
    [InlineData("pt-br", 25)]
    [InlineData("es-es", 5)]
    public void Generate_ShouldReturnCorrectCount(string locale, int count)
    {
        var result = UserFaker.Generate(count, locale);

        result.Should().HaveCount(count);
    }

    [Fact]
    public void Generate_ShouldPopulateRequiredFields()
    {
        var result = UserFaker.Generate(5, "en-us");

        foreach (var user in result)
        {
            user.Id.Should().NotBeEmpty();
            user.FirstName.Should().NotBeNullOrWhiteSpace();
            user.LastName.Should().NotBeNullOrWhiteSpace();
            user.FullName.Should().NotBeNullOrWhiteSpace();
            user.Email.Should().NotBeNullOrWhiteSpace().And.Contain("@");
            user.Phone.Should().NotBeNullOrWhiteSpace();
            user.Address.Should().NotBeNull();
            user.Address.City.Should().NotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void Generate_PtBr_ShouldReturnValidData()
    {
        var result = UserFaker.Generate(3, "pt-br");

        result.Should().HaveCount(3);
        result.All(u => u.Id != Guid.Empty).Should().BeTrue();
    }
}
