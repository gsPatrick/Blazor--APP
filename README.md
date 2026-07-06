# Blazor App — Login com Google

Aplicação **Blazor WebAssembly** (.NET 8) com uma tela de login moderna (tema dark preto/roxo),
integração com **Google Identity Services (GIS)** e redirecionamento para um **painel** com os
dados do usuário após a autenticação.

O app funciona em **dois modos**:

- **Modo Real** — usa um Client ID real do Google e abre o popup de seleção de conta.
- **Modo Simulação (Mock)** — sem credenciais, exibe um carregamento e retorna um e-mail
  fictício (`usuario.blazor@gmail.com`) após 1,5s. Ótimo para testar rápido.

> Por segurança, **este repositório não contém credenciais**. Veja abaixo onde colocá-las.

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Como rodar

```bash
dotnet run
```

O app sobe em **http://localhost:3000** (porta definida em `Properties/launchSettings.json`).

Sem nenhuma configuração, ele já roda em **Modo Simulação**.

---

## Onde colocar as credenciais (Modo Real)

### 1. Gerar o Client ID no Google Cloud Console

1. Acesse [Google Cloud Console → Credentials](https://console.cloud.google.com/apis/credentials).
2. Clique em **Create Credentials → OAuth client ID**.
3. Em **Application type**, escolha **Web application**.
4. Em **Authorized JavaScript origins**, adicione:
   ```
   http://localhost:3000
   ```
   (adicione também a URL de produção quando publicar).
5. Salve e copie o **Client ID** gerado (formato `xxxx-xxxx.apps.googleusercontent.com`).

> O **Client Secret NÃO é necessário** neste projeto. O fluxo é 100% client-side (GIS),
> então apenas o **Client ID** é usado. Nunca coloque o secret em um app WebAssembly.

### 2. Colar o Client ID no projeto

Abra o arquivo **`Program.cs`** e preencha o campo `ClientId`:

```csharp
builder.Services.AddSingleton(new GoogleAuthOptions
{
    // >>> COLOQUE AQUI O SEU CLIENT ID DO GOOGLE <<<
    ClientId = "SEU_CLIENT_ID.apps.googleusercontent.com",
    ForceMock = false
});
```

- Se `ClientId` estiver **vazio** → o app roda em **Modo Simulação** automaticamente.
- Se `ClientId` estiver **preenchido** → o app roda em **Modo Real** (popup do Google).
- Para forçar a simulação mesmo com o Client ID preenchido, defina `ForceMock = true`.

### 3. Rodar novamente

```bash
dotnet run
```

Clique em **"Entrar com o Google"**, escolha a conta e você será redirecionado ao painel
com seu nome, e-mail e foto reais.

---

## Estrutura do projeto

```
BlazorApp/
├── Program.cs                     # Configuração (ClientId fica AQUI)
├── Pages/
│   ├── Login.razor                # Tela de login (dark, 50/50)
│   ├── Login.razor.css
│   ├── Painel.razor               # Painel exibido após o login
│   └── Painel.razor.css
├── Services/
│   ├── GoogleAuthOptions.cs       # Opções (ClientId / ForceMock / UseMock)
│   ├── GoogleAuthService.cs       # Login real (GIS) + mock; decodifica o JWT
│   ├── GoogleUser.cs              # Dados do usuário (email, nome, foto)
│   └── UserSession.cs             # Sessão do usuário entre as páginas
├── wwwroot/
│   ├── index.html                 # Carrega o script do Google Identity Services
│   ├── js/googleAuth.js           # Interop com o GIS (popup + credential)
│   └── css/app.css
└── Properties/launchSettings.json # Porta 3000 (origem autorizada no Google)
```

## Como funciona o Modo Real (resumo técnico)

1. `wwwroot/js/googleAuth.js` inicializa o **Google Identity Services** com o seu Client ID
   e abre o popup de seleção de conta.
2. O Google devolve um **JWT (Credential)**.
3. `GoogleAuthService.cs` decodifica o payload do JWT em C# e extrai o campo `email`.
4. O usuário é salvo em `UserSession` e a aplicação redireciona para `/painel`.
