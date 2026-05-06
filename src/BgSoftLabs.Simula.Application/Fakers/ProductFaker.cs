using Bogus;
using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Helpers;

namespace BgSoftLabs.Simula.Application.Fakers;

public static class ProductFaker
{
    public static IReadOnlyList<ProductDto> Generate(int count, string locale)
    {
        var bogusLocale = LocaleHelper.ResolveBogusLocale(locale);

        var faker = new Faker<ProductDto>(bogusLocale)
            .RuleFor(p => p.Id, _ => Guid.NewGuid())
            .RuleFor(p => p.Name, f => f.Commerce.ProductName())
            .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Category, f => f.Commerce.Department())
            .RuleFor(p => p.Sku, f => f.Commerce.Ean8())
            .RuleFor(p => p.RawPrice, f => Math.Round(decimal.Parse(f.Commerce.Price()), 2))
            .RuleFor(p => p.FormattedPrice, (_, p) => LocaleHelper.FormatPrice(p.RawPrice, locale))
            .RuleFor(p => p.Stock, f => f.Random.Int(0, 500))
            .RuleFor(p => p.Rating, f => Math.Round(f.Random.Double(1.0, 5.0), 1))
            .RuleFor(p => p.ImageUrl, f => f.Image.PicsumUrl(400, 400))
            .RuleFor(p => p.Brand, f => f.Company.CompanyName());

        return faker.Generate(count);
    }
}
