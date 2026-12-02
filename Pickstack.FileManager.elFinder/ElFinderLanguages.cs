using Pickstack.Abstractions;

namespace Pickstack.FileManager.elFinder;

/// <summary>
/// elFinder language file names. The file is <c>js/i18n/elfinder.{code}.js</c> under the client directory.
/// English is the default and has no extra file.
/// </summary>
internal static class ElFinderLanguages
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ar"] = "ar",
        ["de"] = "de",
        ["es"] = "es",
        ["fr"] = "fr",
        ["fr-CA"] = "fr_CA",
        ["he"] = "he",
        ["id"] = "id",
        ["it"] = "it",
        ["ja"] = "ja",
        ["ko"] = "ko",
        ["nl"] = "nl",
        ["pl"] = "pl",
        ["pt-BR"] = "pt_BR",
        ["ru"] = "ru",
        ["sv"] = "sv",
        ["tr"] = "tr",
        ["vi"] = "vi",
        ["zh-Hans"] = "zh_CN",
        ["zh-Hant"] = "zh_TW",
    };

    /// <summary>The elFinder language name for <paramref name="culture"/>, or <see langword="null"/> when that copy has no file.</summary>
    public static string? Code(string? culture) => PickstackCulture.Map(culture, Codes);
}