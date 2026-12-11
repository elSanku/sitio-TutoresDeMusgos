//INI SPEC-004
using Tutores.Domain.Checkout;

namespace Tutores.Web.Infrastructure;

public enum ContactSubmitStatus
{
    Success,
    SpamBlocked,
    UnavailableOrFailed
}

public sealed record ContactSubmitResult(
    ContactSubmitStatus Status,
    string? ErrorMessage = null)
{
    public static ContactSubmitResult Success() =>
        new(ContactSubmitStatus.Success);

    public static ContactSubmitResult SpamBlocked() =>
        new(ContactSubmitStatus.SpamBlocked);

    public static ContactSubmitResult Unavailable(string errorMessage) =>
        new(ContactSubmitStatus.UnavailableOrFailed, errorMessage);
}

/// <summary>
/// Contrato desacoplado de envío de consultas: Netlify Forms en V1 y API en V2.
/// </summary>
public interface IContactGateway
{
    Task<ContactSubmitResult> SubmitAsync(
        ContactForm form,
        CancellationToken cancellationToken = default);
}
//FIN SPEC-004
