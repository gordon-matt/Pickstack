using System.Globalization;

namespace Pickstack.Abstractions;

/// <summary>
/// The UI culture for the request that is rendering a file manager or an editor.
/// Adapters read it while building provider configuration. A host sets it with request localization.
/// </summary>
public static class PickstackCulture
{
    /// <summary>
    /// The current UI culture, such as <c>fr-FR</c>.
    /// <see langword="null"/> when the culture is invariant, so an adapter keeps its own English default.
    /// </summary>
    public static string? Tag
    {
        get
        {
            string name = CultureInfo.CurrentUICulture.Name;
            return name.Length == 0 ? null : name;
        }
    }

    /// <summary>
    /// <paramref name="pinned"/> when it is not blank, otherwise <see cref="Tag"/>.
    /// A site that names one language for every visitor uses the pinned value.
    /// </summary>
    /// <param name="pinned">An IETF tag from the adapter options, or <see langword="null"/>.</param>
    /// <returns>The tag to pass to the underlying product, or <see langword="null"/> for its English default.</returns>
    public static string? Choose(string? pinned) =>
        string.IsNullOrWhiteSpace(pinned) ? Tag : pinned.Trim();

    /// <summary>
    /// The product language code for <paramref name="culture"/>.
    /// The culture is tried, then each parent, so <c>fr-CA</c> can use an entry stored under <c>fr</c>.
    /// An unknown culture, or a culture with no entry, returns <see langword="null"/>.
    /// </summary>
    /// <param name="culture">An IETF tag, or <see langword="null"/>.</param>
    /// <param name="codes">Product language codes keyed by IETF tag. Comparison ignores case.</param>
    /// <returns>The product code, or <see langword="null"/> when that product has no language for the culture.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="codes"/> is <see langword="null"/>.</exception>
    public static string? Map(string? culture, IReadOnlyDictionary<string, string> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        if (string.IsNullOrWhiteSpace(culture))
        {
            return null;
        }

        string current = culture.Trim().Replace('_', '-');
        try
        {
            var info = CultureInfo.GetCultureInfo(current);
            while (info.Name.Length > 0)
            {
                if (codes.TryGetValue(info.Name, out string? code) && !string.IsNullOrEmpty(code))
                {
                    return code;
                }

                info = info.Parent;
            }
        }
        catch (CultureNotFoundException)
        {
            return codes.TryGetValue(current, out string? code) && !string.IsNullOrEmpty(code) ? code : null;
        }

        return null;
    }
}