
using System.Text.Json;
using Microsoft.JSInterop;

namespace UltimateCosmetique.Client.Services;

public class PanierService
{
    private readonly IJSRuntime js;
    private const string CleStockage = "ultimate-panier";

    public List<ArticlePanier> Articles { get; private set; } = new();

    public event Action? OnChange;

    public PanierService(IJSRuntime jsRuntime)
    {
        js = jsRuntime;
    }

    public decimal Total =>
        Articles.Sum(a => a.PrixUnitaire * a.Quantite);

    public int NombreArticles =>
        Articles.Sum(a => a.Quantite);

    public async Task InitialiserAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>(
                "ultimateCart.get");

            if (!string.IsNullOrWhiteSpace(json))
            {
                Articles = JsonSerializer.Deserialize<List<ArticlePanier>>(json)
                           ?? new();
            }
        }
        catch
        {
            Articles = new();
        }

        OnChange?.Invoke();
    }

    public async Task AjouterAsync(ArticlePanier article)
    {
        var existant = Articles.FirstOrDefault(
            a => a.ProduitId == article.ProduitId);

        if (existant != null)
        {
            existant.Quantite++;
        }
        else
        {
            article.Quantite = 1;
            Articles.Add(article);
        }

        await SauvegarderAsync();
    }

    public async Task ModifierQuantiteAsync(int produitId, int quantite)
    {
        var article = Articles.FirstOrDefault(
            a => a.ProduitId == produitId);

        if (article == null)
            return;

        if (quantite <= 0)
            Articles.Remove(article);
        else
            article.Quantite = quantite;

        await SauvegarderAsync();
    }

    public async Task SupprimerAsync(int produitId)
    {
        Articles.RemoveAll(a => a.ProduitId == produitId);
        await SauvegarderAsync();
    }

    public async Task ViderAsync()
    {
        Articles.Clear();
        await SauvegarderAsync();
    }

    private async Task SauvegarderAsync()
    {
        var json = JsonSerializer.Serialize(Articles);

        await js.InvokeVoidAsync("ultimateCart.set", json);

        OnChange?.Invoke();
    }

    public class ArticlePanier
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; } = "";
        public string SKU { get; set; } = "";
        public string? ImageUrl { get; set; }
        public decimal Prix { get; set; }
        public decimal? PrixPromotionnel { get; set; }
        public int Quantite { get; set; } = 1;

        public decimal PrixUnitaire =>
            PrixPromotionnel.HasValue &&
            PrixPromotionnel.Value > 0 &&
            PrixPromotionnel.Value < Prix
                ? PrixPromotionnel.Value
                : Prix;
    }
}
