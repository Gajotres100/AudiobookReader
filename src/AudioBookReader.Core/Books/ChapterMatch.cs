using System.Text.RegularExpressions;
using AudioBookReader.Core.Models;

namespace AudioBookReader.Core.Books;

/// <summary>
/// Pairs an ebook's chapter with the audiobook's by the number both give it.
///
/// The two sides rarely divide a book the same way — the recording has opening credits and an
/// introduction, the ebook a dedication — so neither position in the list nor a proportion of the
/// book says which recorded chapter "33. Spreading out" is. Its number does: "Chapter 33: Spreading
/// Out". Titles written either way, with or without the word, with a dot, comma or colon.
/// </summary>
public static partial class ChapterMatch
{
    /// <summary>The number a chapter title starts with — "1.Ruh-roh", "Chapter 34: Meetup", "39, PAV Battle" — or null.</summary>
    public static int? NumberOf(string? title)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;

        var match = Numbered().Match(title);
        return match.Success && int.TryParse(match.Groups["n"].Value, out var n) ? n : null;
    }

    /// <summary>
    /// The audiobook's chapter numbered as <paramref name="ebookTitle"/> is, or null when there is
    /// not exactly one — a book whose parts each start again from one.
    ///
    /// The number alone, not the name: the two sides spell names their own way ("Take Down" and
    /// "Takedown", "DERALICT" and "Derelict") and now and then name a chapter differently outright.
    /// Whether the numbering is shared at all is for the caller to judge from where the chapter is.
    /// </summary>
    public static Chapter? Find(string? ebookTitle, IEnumerable<Chapter> audioChapters)
    {
        if (NumberOf(ebookTitle) is not { } number) return null;

        var candidates = audioChapters.Where(c => NumberOf(c.Title) == number).ToList();
        return candidates.Count == 1 ? candidates[0] : null;
    }

    [GeneratedRegex(@"^\s*(?:(?:chapter|poglavlje|ch\.?)\s*)?(?<n>\d{1,3})(?=\s|[.,:;)\-–—]|$)[\s.,:;)\-–—]*", RegexOptions.IgnoreCase)]
    private static partial Regex Numbered();
}
