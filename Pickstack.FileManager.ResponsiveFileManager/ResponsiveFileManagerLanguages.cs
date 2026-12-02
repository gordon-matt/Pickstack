using Pickstack.Abstractions;

namespace Pickstack.FileManager.ResponsiveFileManager;

/// <summary>Responsive File Manager dialog language names. The PHP package ships these files and no others.</summary>
internal static class ResponsiveFileManagerLanguages
{
    private static readonly Dictionary<string, string> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["de"] = "de",
        ["es"] = "es",
        ["fr"] = "fr_FR",
        ["he"] = "he_IL",
        ["id"] = "id",
        ["it"] = "it",
        ["ja"] = "ja",
        ["nl"] = "nl",
        ["pl"] = "pl",
        ["pt"] = "pt_PT",
        ["pt-BR"] = "pt_BR",
        ["ru"] = "ru",
        ["sv"] = "sv_SE",
        ["tr"] = "tr_TR",
        ["vi"] = "vi",
        ["zh-Hans"] = "zh_CN",
    };

    /// <summary>The dialog language for <paramref name="culture"/>, or <see langword="null"/> when the package has no file.</summary>
    public static string? Code(string? culture) => PickstackCulture.Map(culture, Codes);
}