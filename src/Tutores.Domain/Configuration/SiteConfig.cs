//INI SPEC-001
namespace Tutores.Domain.Configuration;

public sealed record SiteConfig
{
    public string BrandName { get; init; } = "Musgo Vivo";
    public string WhatsAppNumber { get; init; } = "56900000000";
    public string InstagramHandle { get; init; } = "@musgovivo.cl";
    public string SiteBaseUrl { get; init; } = "https://musgovivo.netlify.app";
    //INI SPEC-004

    public string GetInstagramUrl()
    {
        var handle = (InstagramHandle ?? string.Empty).Trim().TrimStart('@').Trim();
        if (string.IsNullOrEmpty(handle))
        {
            handle = "musgovivo.cl";
        }

        return $"https://www.instagram.com/{handle}/";
    }

    public string GetDirectWhatsAppUrl() =>
        $"https://wa.me/{ExtractDigits(WhatsAppNumber)}";

    internal static string ExtractDigits(string? value)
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
