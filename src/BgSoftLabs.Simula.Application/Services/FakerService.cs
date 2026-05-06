using BgSoftLabs.Simula.Application.DTOs;
using BgSoftLabs.Simula.Application.Fakers;
using BgSoftLabs.Simula.Application.Helpers;
using BgSoftLabs.Simula.Application.Interfaces;

namespace BgSoftLabs.Simula.Application.Services;

public class FakerService : IFakerService
{
    private static string NormalizeLocale(string locale)
        => LocaleHelper.IsSupported(locale) ? locale : "en-us";

    public GenerateResponse<UserDto> GenerateUsers(GenerateRequest request)
    {
        var locale = NormalizeLocale(request.Locale);
        var data = UserFaker.Generate(request.GenerateRecords, locale);
        return new GenerateResponse<UserDto>
        {
            TotalGenerated = data.Count,
            Locale = locale,
            EntityType = "users",
            Data = data
        };
    }

    public GenerateResponse<BookDto> GenerateBooks(GenerateRequest request)
    {
        var locale = NormalizeLocale(request.Locale);
        var data = BookFaker.Generate(request.GenerateRecords, locale);
        return new GenerateResponse<BookDto>
        {
            TotalGenerated = data.Count,
            Locale = locale,
            EntityType = "books",
            Data = data
        };
    }

    public GenerateResponse<ProductDto> GenerateProducts(GenerateRequest request)
    {
        var locale = NormalizeLocale(request.Locale);
        var data = ProductFaker.Generate(request.GenerateRecords, locale);
        return new GenerateResponse<ProductDto>
        {
            TotalGenerated = data.Count,
            Locale = locale,
            EntityType = "products",
            Data = data
        };
    }

    public GenerateResponse<OrderDto> GenerateOrders(GenerateRequest request)
    {
        var locale = NormalizeLocale(request.Locale);
        var data = OrderFaker.Generate(request.GenerateRecords, locale);
        return new GenerateResponse<OrderDto>
        {
            TotalGenerated = data.Count,
            Locale = locale,
            EntityType = "orders",
            Data = data
        };
    }
}
