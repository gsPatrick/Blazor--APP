namespace BlazorApp.Services;

/// <summary>
/// Configuração da autenticação Google usada pelo <see cref="GoogleAuthService"/>.
/// </summary>
public class GoogleAuthOptions
{
    /// <summary>
    /// Client ID OAuth 2.0 gerado no Google Cloud Console
    /// (APIs &amp; Services &gt; Credentials &gt; OAuth 2.0 Client IDs).
    /// Deixe vazio para forçar o modo simulação.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Quando verdadeiro, força o modo simulação mesmo que o <see cref="ClientId"/> esteja preenchido.
    /// </summary>
    public bool ForceMock { get; set; }

    /// <summary>
    /// Indica se o serviço deve operar em modo simulação.
    /// É verdadeiro quando não há Client ID configurado OU quando <see cref="ForceMock"/> é verdadeiro.
    /// </summary>
    public bool UseMock => ForceMock || string.IsNullOrWhiteSpace(ClientId);
}
