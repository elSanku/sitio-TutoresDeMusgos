//INI SPEC-004
using Tutores.Domain.Checkout;

namespace Tutores.Web.Infrastructure;

public sealed class NetlifyContactGateway : IContactGateway
{
    private const string FormName = "contacto";
    private const string LocalEnvironmentMessage =
        "El formulario automático opera al publicar el sitio en Netlify. Puedes reintentar o enviar tu consulta directo por WhatsApp.";
    private const string UnavailableMessage =
        "No pudimos enviar tu consulta en este momento. Puedes reintentar o escribirnos directo por WhatsApp.";

    private readonly HttpClient _httpClient;

    public NetlifyContactGateway(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ContactSubmitResult> SubmitAsync(
        ContactForm form,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(form);

        var normalized = form.Normalize();
        if (normalized.IsSpamTrapTriggered)
        {
            return ContactSubmitResult.SpamBlocked();
        }

        if (IsLocalEnvironment(_httpClient.BaseAddress))
        {
            return ContactSubmitResult.Unavailable(LocalEnvironmentMessage);
        }

        var payload = new KeyValuePair<string, string>[]
        {
            new("form-name", FormName),
            new("nombre", normalized.Name),
            new("email", normalized.Email),
            new("telefono", normalized.Phone),
            new("motivo", normalized.Subject),
            new("mensaje", normalized.Message),
            new("bot-field", string.Empty)
        };

        try
        {
            using var content = new FormUrlEncodedContent(payload);
            using var response = await _httpClient.PostAsync(string.Empty, content, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ContactSubmitResult.Unavailable(UnavailableMessage);
            }

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (IsSpaFallbackResponse(responseBody))
            {
                return ContactSubmitResult.Unavailable(UnavailableMessage);
            }

            return ContactSubmitResult.Success();
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested &&
                                   ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            return ContactSubmitResult.Unavailable(UnavailableMessage);
        }
    }

    private static bool IsLocalEnvironment(Uri? baseAddress)
    {
        if (baseAddress is null || !baseAddress.IsAbsoluteUri)
        {
            return false;
        }

        return baseAddress.IsLoopback
            || string.Equals(baseAddress.Host, "localhost", StringComparison.OrdinalIgnoreCase)
            || string.Equals(baseAddress.Host, "127.0.0.1", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSpaFallbackResponse(string responseBody) =>
        !string.IsNullOrEmpty(responseBody) &&
        (responseBody.Contains("id=\"app\"", StringComparison.OrdinalIgnoreCase) ||
         responseBody.Contains("blazor.webassembly", StringComparison.OrdinalIgnoreCase));
}
//FIN SPEC-004
