using System.Globalization;
using System.Text;

namespace AudioBookReader.Core.Servers;

/// <summary>
/// Finds books on a server's shelves by what someone remembers of them.
///
/// Every word typed has to appear somewhere in the title, the author or the series, in any order,
/// so "taylor bob" finds Bobiverse and "bobiverse 6" finds its sixth book. Case and accents are
/// ignored: a phone keyboard typing "citko" or "Zivot" means "Čitko" and "Život".
/// </summary>
public static class ServerBookSearch
{
    public static bool Matches(ServerBook book, string? query)
    {
        var words = Words(query);
        if (words.Length == 0) return true;

        var haystack = Fold($"{book.Title} {book.Author} {book.Series} {(string.IsNullOrEmpty(book.Sequence) ? "" : "#" + book.Sequence)} {book.Sequence}");
        return words.All(haystack.Contains);
    }

    public static bool IsEmpty(string? query) => Words(query).Length == 0;

    private static string[] Words(string? query) =>
        string.IsNullOrWhiteSpace(query)
            ? []
            : Fold(query).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Lower case, without accents, with đ as d — which Unicode does not decompose.</summary>
    private static string Fold(string text)
    {
        var builder = new StringBuilder(text.Length);

        foreach (var c in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;

            builder.Append(c switch
            {
                'đ' or 'Đ' => 'd',
                _ => char.ToLowerInvariant(c),
            });
        }

        return builder.ToString();
    }
}
