using Pickstack.Abstractions;

namespace Pickstack.RichTextEditor.CkEditor;

/// <summary>CKEditor 4 language codes. The editor loads <c>lang/{code}.js</c> beside <c>ckeditor.js</c>.</summary>
internal static class CkEditorLanguages
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ar"] = "ar",
        ["de"] = "de",
        ["es"] = "es",
        ["es-MX"] = "es-mx",
        ["fr"] = "fr",
        ["fr-CA"] = "fr-ca",
        ["he"] = "he",
        ["hi"] = "hi",
        ["id"] = "id",
        ["it"] = "it",
        ["ja"] = "ja",
        ["ko"] = "ko",
        ["nl"] = "nl",
        ["pl"] = "pl",
        ["pt"] = "pt",
        ["pt-BR"] = "pt-br",
        ["ru"] = "ru",
        ["sv"] = "sv",
        ["tr"] = "tr",
        ["vi"] = "vi",
        ["zh-Hans"] = "zh-cn",
        ["zh-Hant"] = "zh",
    };

    /// <summary>The CKEditor language code for <paramref name="culture"/>, or <see langword="null"/> when the build has no file for it.</summary>
    public static string? Code(string? culture) => PickstackCulture.Map(culture, Codes);
}