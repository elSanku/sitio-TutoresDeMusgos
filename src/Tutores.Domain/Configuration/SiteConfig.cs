//INI SPEC-001
namespace Tutores.Domain.Configuration;

public sealed record SiteConfig
{
    public string BrandName { get; init; } = "Musgo Vivo";
    public string WhatsAppNumber { get; init; } = "56900000000";
    public string InstagramHandle { get; init; } = "@musgovivo.cl";
    public string SiteBaseUrl { get; init; } = "https://musgovivo.netlify.app";
}
//FIN SPEC-001
