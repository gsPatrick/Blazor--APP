using BlazorApp;
using BlazorApp.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Configuração central da autenticação Google.
// Para usar o MODO REAL, informe o ClientId gerado no Google Cloud Console.
// Deixe o ClientId vazio (ou UseMock = true) para forçar o MODO SIMULAÇÃO.
builder.Services.AddSingleton(new GoogleAuthOptions
{
    // >>> COLOQUE AQUI O SEU CLIENT ID DO GOOGLE <<<
    // Client ID OAuth 2.0 (tipo "Web application") gerado no Google Cloud Console.
    // Com http://localhost:3000 registrado em "Authorized JavaScript origins".
    // Deixe vazio ("") para rodar em MODO SIMULAÇÃO (e-mail fictício, sem Google real).
    // Obs.: o Client Secret NÃO é usado no fluxo client-side (GIS) — apenas o Client ID.
    ClientId = "",
    // Defina como true para forçar o modo simulação mesmo com o ClientId preenchido.
    ForceMock = false
});

builder.Services.AddScoped<GoogleAuthService>();
builder.Services.AddScoped<UserSession>();

await builder.Build().RunAsync();
