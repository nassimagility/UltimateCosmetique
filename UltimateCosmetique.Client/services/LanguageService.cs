
using Microsoft.JSInterop;

namespace UltimateCosmetique.Client.Services;

public class LanguageService
{
    private IJSRuntime? js;

    public string Current { get; private set; } = "ar";

    public bool IsArabic => Current == "ar";

    public event Action? OnChange;

    public async Task InitializeAsync(IJSRuntime runtime)
    {
        js = runtime;

        try
        {
            var saved = await js.InvokeAsync<string?>(
                "ultimateLanguage.get");

            Current = saved == "fr" ? "fr" : "ar";
        }
        catch
        {
            Current = "ar";
        }

        await ApplyAsync();
    }

    public async Task SetLanguageAsync(string language)
    {
        Current = language == "fr" ? "fr" : "ar";

        if (js is not null)
        {
            await js.InvokeVoidAsync(
                "ultimateLanguage.set", Current);

            await ApplyAsync();
        }

        OnChange?.Invoke();
    }

    private async Task ApplyAsync()
    {
        if (js is not null)
        {
            await js.InvokeVoidAsync(
                "ultimateLanguage.apply", Current);
        }
    }

    public string Text(string french, string arabic)
    {
        return IsArabic ? arabic : french;
    }
}
