namespace BlazorApp.Services;

/// <summary>
/// Representa os dados básicos do usuário extraídos do JWT (Credential) devolvido pelo Google.
/// </summary>
public class GoogleUser
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty;

    /// <summary>Indica se o resultado veio do fluxo simulado (mock) em vez do Google real.</summary>
    public bool IsMock { get; set; }
}
