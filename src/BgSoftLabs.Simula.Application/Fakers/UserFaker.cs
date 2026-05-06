using Bogus;
using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Helpers;

namespace BgSoftLabs.Simula.Application.Fakers;

public static class UserFaker
{
    public static IReadOnlyList<UserDto> Generate(int count, string locale)
    {
        var bogusLocale = LocaleHelper.ResolveBogusLocale(locale);

        var faker = new Faker<UserDto>(bogusLocale)
            .RuleFor(u => u.Id, _ => Guid.NewGuid())
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.FullName, (_, u) => $"{u.FirstName} {u.LastName}")
            .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.FirstName, u.LastName))
            .RuleFor(u => u.Phone, f => f.Phone.PhoneNumber())
            .RuleFor(u => u.UserName, (f, u) => f.Internet.UserName(u.FirstName, u.LastName))
            .RuleFor(u => u.AvatarUrl, f => f.Internet.Avatar())
            .RuleFor(u => u.DateOfBirth, f => f.Person.DateOfBirth)
            .RuleFor(u => u.Gender, f => f.Person.Gender.ToString())
            .RuleFor(u => u.Address, f => new AddressDto
            {
                Street = f.Address.StreetAddress(),
                City = f.Address.City(),
                State = f.Address.State(),
                ZipCode = f.Address.ZipCode(),
                Country = f.Address.Country()
            });

        return faker.Generate(count);
    }
}
