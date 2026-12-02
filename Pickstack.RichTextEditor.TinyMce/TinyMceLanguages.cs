using Pickstack.Abstractions;

namespace Pickstack.RichTextEditor.TinyMce;

/// <summary>TinyMCE language codes for the cultures this adapter knows. English is omitted because TinyMCE ships it.</summary>
internal static class TinyMceLanguages
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ar"] = "ar",
        ["de"] = "de",
        ["de-AT"] = "de_AT",
        ["es"] = "es",
        ["es-MX"] = "es_MX",
        ["fr"] = "fr_FR",
        ["he"] = "he_IL",
        ["id"] = "id",
        ["it"] = "it",
        ["ja"] = "ja",
        ["ko"] = "ko_KR",
        ["nl"] = "nl",
        ["pl"] = "pl",
        ["pt"] = "pt_PT",
        ["pt-BR"] = "pt_BR",
        ["ru"] = "ru",
        ["sv"] = "sv_SE",
        ["tr"] = "tr",
        ["zh-Hans"] = "zh_CN",
        ["zh-Hant"] = "zh_TW",
    };

    /// <summary>The TinyMCE code for <paramref name="culture"/>, or <see langword="null"/> when TinyMCE has no pack for it.</summary>
    public static string? Code(string? culture) => PickstackCulture.Map(culture, Codes);
}