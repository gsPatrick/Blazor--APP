namespace BlazorApp.Services;

/// <summary>
/// Guarda o usuário autenticado durante a sessão (compartilhado entre as páginas).
/// Em Blazor WebAssembly um serviço "scoped" vive enquanto a aba estiver aberta.
/// </summary>
public class UserSession
{
    public GoogleUser? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public void SignIn(GoogleUser user) => CurrentUser = user;

    public void SignOut() => CurrentUser = null;
}
