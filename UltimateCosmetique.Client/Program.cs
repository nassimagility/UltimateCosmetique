
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using UltimateCosmetique.Client;
using UltimateCosmetique.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Connexion à l'API Cloudflare UltimateCosmetique
builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri("https://ultimatecosmetique.nassim-agility.workers.dev/")
    });

// Service de gestion des langues arabe et français
builder.Services.AddScoped<LanguageService>();

// Service de gestion du panier
builder.Services.AddScoped<PanierService>();

await builder.Build().RunAsync();
