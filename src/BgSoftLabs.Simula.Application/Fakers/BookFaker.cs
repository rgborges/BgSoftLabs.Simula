using Bogus;
using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Helpers;

namespace BgSoftLabs.Simula.Application.Fakers;

public static class BookFaker
{
    private static readonly string[] Genres =
        ["Fiction", "Non-Fiction", "Science Fiction", "Mystery", "Biography", "Fantasy", "History", "Self-Help", "Romance", "Thriller"];

    public static IReadOnlyList<BookDto> Generate(int count, string locale)
    {
        var bogusLocale = LocaleHelper.ResolveBogusLocale(locale);

        var faker = new Faker<BookDto>(bogusLocale)
            .RuleFor(b => b.Id, _ => Guid.NewGuid())
            .RuleFor(b => b.Title, f => f.Lorem.Sentence(f.Random.Int(2, 5)).TrimEnd('.'))
            .RuleFor(b => b.Author, f => f.Name.FullName())
            .RuleFor(b => b.Isbn, f => f.Commerce.Ean13())
            .RuleFor(b => b.Genre, f => f.PickRandom(Genres))
            .RuleFor(b => b.Publisher, f => f.Company.CompanyName())
            .RuleFor(b => b.PublishedDate, f => f.Date.Past(30))
            .RuleFor(b => b.Pages, f => f.Random.Int(100, 1200))
            .RuleFor(b => b.Description, f => f.Lorem.Paragraph())
            .RuleFor(b => b.CoverUrl, f => f.Image.PicsumUrl(300, 450))
            .RuleFor(b => b.RawPrice, f => Math.Round(f.Random.Decimal(4.99m, 79.99m), 2))
            .RuleFor(b => b.FormattedPrice, (_, b) => LocaleHelper.FormatPrice(b.RawPrice, locale))
            .RuleFor(b => b.Language, _ => locale);

        return faker.Generate(count);
    }
}
