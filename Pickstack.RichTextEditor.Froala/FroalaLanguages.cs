using Pickstack.Abstractions;

namespace Pickstack.RichTextEditor.Froala;

/// <summary>Froala language file names for the cultures this adapter knows. English is the editor default.</summary>
internal static class FroalaLanguages
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ar"] = "ar",
        ["de"] = "de",
        ["es"] = "es",
        ["fr"] = "fr",
        ["he"] = "he",
        ["id"] = "id",
        ["it"] = "it",
        ["ja"] = "ja",
        ["ko"] = "ko",
        ["nl"] = "nl",
        ["pl"] = "pl",
        ["pt"] = "pt_pt",
        ["pt-BR"] = "pt_br",
        ["ru"] = "ru",
        ["sv"] = "sv",
        ["tr"] = "tr",
        ["vi"] = "vi",
        ["zh-Hans"] = "zh_cn",
        ["zh-Hant"] = "zh_tw",
    };

    /// <summary>The Froala language file name for <paramref name="culture"/>, or <see langword="null"/> when Froala has none.</summary>
    public static string? Code(string? culture) => PickstackCulture.Map(culture, Codes);
}