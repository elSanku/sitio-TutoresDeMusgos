//INI SPEC-007
using System.Text.Encodings.Web;
using System.Text.Json;
using Tutores.Domain.Configuration;
using Tutores.Domain.Entities;

namespace Tutores.Domain.Seo;

public static class SeoStructuredDataBuilder
{
    public const string DefaultOgImageRelativePath = "images/og-tutores.jpg";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string BuildCanonicalUrl(SiteConfig config, string? relativePath)
    {
        ArgumentNullException.ThrowIfNull(config);

        var baseUrl = NormalizeBaseUrl(config.SiteBaseUrl);
        if (string.IsNullOrWhiteSpace(relativePath) || relativePath.Trim() == "/")
        {
            return $"{baseUrl}/";
        }

        var cleanPath = relativePath.Trim().TrimStart('/');
        return $"{baseUrl}/{cleanPath}";
    }

    public static string BuildAbsoluteAssetUrl(SiteConfig config, string? assetPath)
    {
        ArgumentNullException.ThrowIfNull(config);

        var baseUrl = NormalizeBaseUrl(config.SiteBaseUrl);
        if (string.IsNullOrWhiteSpace(assetPath))
        {
            return $"{baseUrl}/{DefaultOgImageRelativePath}";
        }

        var trimmed = assetPath.Trim();
        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var absoluteUri) &&
            (absoluteUri.Scheme == Uri.UriSchemeHttp || absoluteUri.Scheme == Uri.UriSchemeHttps))
        {
            return absoluteUri.ToString();
        }

        return $"{baseUrl}/{trimmed.TrimStart('/')}";
    }

    public static string BuildLocalBusinessJsonLd(SiteConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        var brandName = string.IsNullOrWhiteSpace(config.BrandName)
            //INI SPEC-009
            ? SiteConfig.DefaultBrandName
            //FIN SPEC-009
            : config.BrandName.Trim();
        var canonicalHome = BuildCanonicalUrl(config, "/");
        var ogImageUrl = BuildAbsoluteAssetUrl(config, DefaultOgImageRelativePath);
        var digits = SiteConfig.ExtractDigits(config.WhatsAppNumber);

        var payload = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Store",
            ["name"] = brandName,
            ["description"] = "Tutores verticales autoportantes de musgo Sphagnum en Santiago, Chile. Malla rígida sin fierro interno ni pudrición, con tramo de anclaje directo en maceta.",
            ["url"] = canonicalHome,
            ["image"] = ogImageUrl,
            ["areaServed"] = "Gran Santiago, Chile",
            ["priceRange"] = "$$",
            ["address"] = new Dictionary<string, string>
            {
                ["@type"] = "PostalAddress",
                ["addressLocality"] = "Santiago",
                ["addressRegion"] = "Región Metropolitana",
                ["addressCountry"] = "CL"
            },
            ["sameAs"] = new[] { config.GetInstagramUrl() }
        };

        if (!string.IsNullOrEmpty(digits))
        {
            payload["telephone"] = $"+{digits}";
        }

        //INI SPEC-009
        return SerializeSafeJsonLd(payload);
        //FIN SPEC-009
    }

    public static string BuildCatalogJsonLd(SiteConfig config, IEnumerable<Product>? products)
    {
        ArgumentNullException.ThrowIfNull(config);

        var brandName = string.IsNullOrWhiteSpace(config.BrandName)
            //INI SPEC-009
            ? SiteConfig.DefaultBrandName
            //FIN SPEC-009
            : config.BrandName.Trim();
        var catalogUrl = BuildCanonicalUrl(config, "/productos");

        var items = new List<Dictionary<string, object>>();
        if (products is not null)
        {
            var position = 1;
            foreach (var product in products)
            {
                if (product is null || string.IsNullOrWhiteSpace(product.Name) || product.PriceClp <= 0)
                {
                    continue;
                }

                var productUrl = string.IsNullOrWhiteSpace(product.Slug)
                    ? catalogUrl
                    : $"{catalogUrl}?destacado={Uri.EscapeDataString(product.Slug.Trim())}";

                items.Add(new Dictionary<string, object>
                {
                    ["@type"] = "ListItem",
                    ["position"] = position++,
                    ["item"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Product",
                        ["name"] = product.Name.Trim(),
                        ["description"] = string.IsNullOrWhiteSpace(product.ShortDescription)
                            ? product.Alt.Trim()
                            : product.ShortDescription.Trim(),
                        ["sku"] = product.Id.Trim(),
                        ["image"] = BuildAbsoluteAssetUrl(config, product.Image),
                        ["url"] = productUrl,
                        ["brand"] = new Dictionary<string, string>
                        {
                            ["@type"] = "Brand",
                            ["name"] = brandName
                        },
                        ["offers"] = new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["priceCurrency"] = "CLP",
                            ["price"] = product.PriceClp,
                            ["availability"] = "https://schema.org/InStock",
                            ["url"] = productUrl
                        }
                    }
                });
            }
        }

        var payload = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "ItemList",
            ["name"] = $"Catálogo de tutores de musgo Sphagnum - {brandName}",
            ["url"] = catalogUrl,
            ["numberOfItems"] = items.Count,
            ["itemListElement"] = items
        };

        //INI SPEC-009
        return SerializeSafeJsonLd(payload);
        //FIN SPEC-009
    }

    //INI SPEC-008
    public static string BuildFaqJsonLd(IEnumerable<FaqItem>? items)
    {
        var entities = new List<Dictionary<string, object>>();
        if (items is not null)
        {
            foreach (var item in items)
            {
                if (item is null || string.IsNullOrWhiteSpace(item.Question) || string.IsNullOrWhiteSpace(item.Answer))
                {
                    continue;
                }

                entities.Add(new Dictionary<string, object>
                {
                    ["@type"] = "Question",
                    ["name"] = item.Question.Trim(),
                    ["acceptedAnswer"] = new Dictionary<string, string>
                    {
                        ["@type"] = "Answer",
                        ["text"] = item.Answer.Trim()
                    }
                });
            }
        }

        var payload = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "FAQPage",
            ["mainEntity"] = entities
        };

        //INI SPEC-009
        return SerializeSafeJsonLd(payload);
        //FIN SPEC-009
    }
    //FIN SPEC-008

    //INI SPEC-009
    private static string SerializeSafeJsonLd<T>(T payload) =>
        JsonSerializer.Serialize(payload, JsonOptions)
            .Replace("</", "<\\/", StringComparison.Ordinal);

    private static string NormalizeBaseUrl(string? baseUrl)
    {
        var trimmed = (baseUrl ?? string.Empty).Trim().TrimEnd('/');
        return string.IsNullOrEmpty(trimmed) ? SiteConfig.DefaultSiteBaseUrl : trimmed;
    }
    //FIN SPEC-009
}
//FIN SPEC-007