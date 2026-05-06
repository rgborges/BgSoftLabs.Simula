using Bogus;
using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Helpers;

namespace BgSoftLabs.Simula.Application.Fakers;

public static class OrderFaker
{
    private static readonly string[] Statuses = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];

    public static IReadOnlyList<OrderDto> Generate(int count, string locale)
    {
        var bogusLocale = LocaleHelper.ResolveBogusLocale(locale);

        var faker = new Faker<OrderDto>(bogusLocale)
            .RuleFor(o => o.Id, _ => Guid.NewGuid())
            .RuleFor(o => o.CustomerId, _ => Guid.NewGuid())
            .RuleFor(o => o.CustomerName, f => f.Name.FullName())
            .RuleFor(o => o.OrderDate, f => f.Date.Recent(60))
            .RuleFor(o => o.Status, f => f.PickRandom(Statuses))
            .RuleFor(o => o.ShippingAddress, f => new AddressDto
            {
                Street = f.Address.StreetAddress(),
                City = f.Address.City(),
                State = f.Address.State(),
                ZipCode = f.Address.ZipCode(),
                Country = f.Address.Country()
            })
            .RuleFor(o => o.Items, f =>
            {
                var itemCount = f.Random.Int(1, 5);
                return Enumerable.Range(0, itemCount).Select(_ =>
                {
                    var unitPrice = Math.Round(decimal.Parse(f.Commerce.Price()), 2);
                    return new OrderItemDto
                    {
                        ProductId = Guid.NewGuid(),
                        ProductName = f.Commerce.ProductName(),
                        Quantity = f.Random.Int(1, 10),
                        RawUnitPrice = unitPrice,
                        FormattedUnitPrice = LocaleHelper.FormatPrice(unitPrice, locale)
                    };
                }).ToList().AsReadOnly();
            })
            .RuleFor(o => o.RawTotal, (_, o) => o.Items.Sum(i => i.RawUnitPrice * i.Quantity))
            .RuleFor(o => o.FormattedTotal, (_, o) => LocaleHelper.FormatPrice(o.RawTotal, locale));

        return faker.Generate(count);
    }
}
