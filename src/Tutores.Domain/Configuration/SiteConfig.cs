//INI SPEC-001
namespace Tutores.Domain.Configuration;

public sealed record SiteConfig
{
    //INI SPEC-009
    public const string DefaultBrandName = "El Wn de los Tutores";
    public const string DefaultWhatsAppNumber = "56900000000";
    public const string DefaultInstagramHandle = "@elwndelostutores";
    public const string DefaultInstagramUser = "elwndelostutores";
    public const string DefaultSiteBaseUrl = "https://elwndelostutores.cl";

    public string BrandName { get; init; } = DefaultBrandName;
    public string WhatsAppNumber { get; init; } = DefaultWhatsAppNumber;
    public string InstagramHandle { get; init; } = DefaultInstagramHandle;
    public string SiteBaseUrl { get; init; } = DefaultSiteBaseUrl;
    //FIN SPEC-009
    //INI SPEC-004

    public string GetInstagramUrl()
    {
        var handle = (InstagramHandle ?? string.Empty).Trim().TrimStart('@').Trim();
        if (string.IsNullOrEmpty(handle))
        {
            //INI SPEC-009
            handle = DefaultInstagramUser;
            //FIN SPEC-009
        }

        return $"https://www.instagram.com/{handle}/";
    }

    public string GetDirectWhatsAppUrl() =>
        $"https://wa.me/{ExtractDigits(WhatsAppNumber)}";

    //INI SPEC-006
    public static string ExtractDigits(string? value)
    //FIN SPEC-006
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var digits = new System.Text.StringBuilder(value.Length);
        foreach (var ch in value)
        {
            if (char.IsDigit(ch))
            {
                digits.Append(ch);
            }
        }

        return digits.ToString();
    }
    //FIN SPEC-004
}
//FIN SPEC-001
