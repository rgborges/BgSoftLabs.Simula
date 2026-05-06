using System.Globalization;

namespace BgSoftLabs.Simula.Application.Helpers;

public static class LocaleHelper
{
    private static readonly Dictionary<string, (string BogusLocale, CultureInfo Culture, string CurrencySymbol)> LocaleMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["en-us"] = ("en", new CultureInfo("en-US"), "U$"),
            ["pt-br"] = ("pt_BR", new CultureInfo("pt-BR"), "R$"),
            ["es-es"] = ("es", new CultureInfo("es-ES"), "€"),
        };

    public static string ResolveBogusLocale(string locale)
        => LocaleMap.TryGetValue(locale, out var entry) ? entry.BogusLocale : "en";

    public static CultureInfo ResolveCulture(string locale)
        => LocaleMap.TryGetValue(locale, out var entry) ? entry.Culture : new CultureInfo("en-US");

    public static string ResolveCurrencySymbol(string locale)
        => LocaleMap.TryGetValue(locale, out var entry) ? entry.CurrencySymbol : "U$";

    public static bool IsSupported(string locale)
        => LocaleMap.ContainsKey(locale);

    public static string FormatPrice(decimal amount, string locale)
    {
        var culture = ResolveCulture(locale);
        var symbol = ResolveCurrencySymbol(locale);
        return $"{symbol} {amount.ToString("N2", culture)}";
    }
}
