using System.Text;
using System.Text.Json;
using Microsoft.JSInterop;

namespace BlazorApp.Services;

/// <summary>
/// Serviço responsável por orquestrar o login com o Google.
///
/// - MODO REAL: usa a biblioteca oficial "Google Identity Services" (GIS) via JS Interop.
///   O JavaScript abre o popup de seleção de conta, recebe o JWT (Credential) e o devolve
///   para o C#, que decodifica o payload e extrai o campo "email".
///
/// - MODO SIMULAÇÃO: quando não há Client ID configurado (ou <see cref="GoogleAuthOptions.ForceMock"/>
///   está ativo), aguarda 1.5s (Task.Delay) e retorna um e-mail fictício.
/// </summary>
public class GoogleAuthService
{
    private readonly IJSRuntime _js;
    private readonly GoogleAuthOptions _options;

    public GoogleAuthService(IJSRuntime js, GoogleAuthOptions options)
    {
        _js = js;
        _options = options;
    }

    public bool IsMockMode => _options.UseMock;

    /// <summary>
    /// Executa o fluxo de login com o Google e devolve os dados do usuário.
    /// </summary>
    public async Task<GoogleUser> SignInAsync()
    {
        if (_options.UseMock)
        {
            return await SignInMockAsync();
        }

        return await SignInRealAsync();
    }

    /// <summary>Fluxo simulado: atraso de 1.5s e e-mail fictício.</summary>
    private static async Task<GoogleUser> SignInMockAsync()
    {
        await Task.Delay(1500);
        return new GoogleUser
        {
            Email = "usuario.blazor@gmail.com",
            Name = "Usuário Blazor (Simulado)",
            IsMock = true
        };
    }

    /// <summary>Fluxo real: JS Interop com Google Identity Services + decodificação do JWT.</summary>
    private async Task<GoogleUser> SignInRealAsync()
    {
        // A função JS resolve a Promise com o JWT (Credential) quando o usuário seleciona a conta.
        var credential = await _js.InvokeAsync<string>("googleAuth.signIn", _options.ClientId);

        if (string.IsNullOrWhiteSpace(credential))
        {
            throw new InvalidOperationException("O Google não retornou uma credencial válida.");
        }

        var user = ParseJwt(credential);
        user.IsMock = false;
        return user;
    }

    /// <summary>
    /// Decodifica o payload de um JWT (sem validar a assinatura, apenas para leitura dos claims)
    /// e extrai os campos email/name/picture.
    /// </summary>
    private static GoogleUser ParseJwt(string jwt)
    {
        var parts = jwt.Split('.');
        if (parts.Length < 2)
        {
            throw new FormatException("JWT em formato inválido.");
        }

        var payloadJson = DecodeBase64Url(parts[1]);
        using var doc = JsonDocument.Parse(payloadJson);
        var root = doc.RootElement;

        return new GoogleUser
        {
            Email = GetString(root, "email"),
            Name = GetString(root, "name"),
            Picture = GetString(root, "picture")
        };
    }

    private static string GetString(JsonElement element, string propertyName)
        => element.TryGetProperty(propertyName, out var value) ? value.GetString() ?? string.Empty : string.Empty;

    private static string DecodeBase64Url(string input)
    {
        var output = input.Replace('-', '+').Replace('_', '/');
        switch (output.Length % 4)
        {
            case 2: output += "=="; break;
            case 3: output += "="; break;
        }

        var bytes = Convert.FromBase64String(output);
        return Encoding.UTF8.GetString(bytes);
    }
}
