using System.Globalization;
using System.Runtime.CompilerServices;
using HtmlAgilityPack;

namespace AudioBookReader.Core.Books;

/// <summary>
/// The book as the reader shows it: one document per chapter, also where a file holds many.
///
/// Calibre and similar converters often put a third of a book in each file, the chapters only
/// anchors inside it. Shown as files, those chapters ran one under the next in a scroll thirty-five
/// chapters long, and a swipe to the next document skipped a third of the book. Each file holding
/// several chapter starts is cut before each of them, so a chapter is a document like in any other
/// book.
///
/// Only the documents change. The plain text, every character offset and every sentence index stay
/// exactly as they were, so alignment, maps, bookmarks, saved places and a package's own overlay —
/// all of which speak in offsets, and all of which read the book themselves — never see the cut.
/// </summary>
public static class ChapterSplit
{
    private static readonly ConditionalWeakTable<BookText, BookText> Made = new();

    /// <summary>
    /// <paramref name="text"/> with every document that holds more than one chapter start cut before
    /// each start after its first; the same instance when nothing needs cutting. Made once per book
    /// text and kept as long as it is.
    /// </summary>
    public static BookText ForReading(BookText text, IEnumerable<int> chapterStarts)
    {
        if (Made.TryGetValue(text, out var made)) return made;

        made = Split(text, chapterStarts);
        Made.AddOrUpdate(text, made);
        return made;
    }

    private static BookText Split(BookText text, IEnumerable<int> chapterStarts)
    {
        var starts = chapterStarts.Where(s => s > 0).Distinct().Order().ToList();

        // For each document, the sentences that open a chapter somewhere after its own first one.
        var cuts = new Dictionary<int, List<(int Boundary, int Sentence)>>();

        foreach (var start in starts)
        {
            if (text.SpineAt(start) is not { } document || start <= document.TextStart || start >= document.TextEnd) continue;
            if (FirstSentenceFrom(text, start) is not { } sentence || sentence.SpineIndex != document.Index) continue;

            // A chapter that begins with the document's first sentence is the document already.
            if (!text.Sentences.Any(s => s.SpineIndex == document.Index && s.Start < start)) continue;

            var list = cuts.TryGetValue(document.Index, out var existing) ? existing : cuts[document.Index] = [];
            if (list.All(c => c.Sentence != sentence.Index)) list.Add((start, sentence.Index));
        }

        if (cuts.Count == 0) return text;

        var spine = new List<SpineDocument>();
        var newIndexOf = new Dictionary<(int Document, int Part), int>();
        var partBoundaries = new Dictionary<int, List<int>>();

        foreach (var document in text.Spine)
        {
            if (!cuts.TryGetValue(document.Index, out var here) || CutHtml(document.Html, here.Select(c => c.Sentence).ToList()) is not { } parts)
            {
                newIndexOf[(document.Index, 0)] = spine.Count;
                partBoundaries[document.Index] = [];
                spine.Add(document with { Index = spine.Count });
                continue;
            }

            var boundaries = here.Select(c => c.Boundary).ToList();
            partBoundaries[document.Index] = boundaries;

            for (var p = 0; p < parts.Count; p++)
            {
                var from = p == 0 ? document.TextStart : boundaries[p - 1];
                var to = p == boundaries.Count ? document.TextEnd : boundaries[p];

                newIndexOf[(document.Index, p)] = spine.Count;
                spine.Add(document with
                {
                    Index = spine.Count,
                    Title = p == 0 ? document.Title : null,
                    TextStart = from,
                    TextEnd = to,
                    Html = parts[p],
                    Anchors = document.Anchors.Where(a => a.Value >= from && (a.Value < to || p == boundaries.Count))
                        .ToDictionary(a => a.Key, a => a.Value),
                });
            }
        }

        var sentences = text.Sentences.Select(s =>
        {
            var boundaries = partBoundaries.GetValueOrDefault(s.SpineIndex) ?? [];
            var part = boundaries.Count(b => s.Start >= b);
            return s with { SpineIndex = newIndexOf[(s.SpineIndex, part)] };
        }).ToList();

        return new BookText
        {
            PlainText = text.PlainText,
            Sentences = sentences,
            Spine = spine,
            Title = text.Title,
            Author = text.Author,
        };
    }

    private static Sentence? FirstSentenceFrom(BookText text, int offset)
    {
        foreach (var sentence in text.Sentences)
            if (sentence.Start >= offset) return sentence;
        return null;
    }

    /// <summary>
    /// The document's HTML cut before the element that opens each of <paramref name="sentences"/>,
    /// every part keeping the elements it sits inside, or null when a cut cannot be placed.
    /// </summary>
    private static List<string>? CutHtml(string html, List<int> sentences)
    {
        var document = new HtmlDocument { OptionWriteEmptyNodes = true, OptionOutputOriginalCase = true };
        document.LoadHtml(html);
        var root = document.DocumentNode;

        var markers = new List<string>();

        foreach (var index in sentences)
        {
            var span = root.SelectSingleNode($"//*[@data-idx='{index.ToString(CultureInfo.InvariantCulture)}']");
            if (span is null) return null;

            // Before the heading the sentence opens, not inside it: up through every element of
            // which the sentence is the very beginning.
            var at = span;
            while (at.ParentNode is { } parent && parent != root && StartsWith(parent, at)) at = parent;

            var marker = $"abr-cut-{markers.Count}";
            at.ParentNode!.InsertBefore(document.CreateComment($"<!--{marker}-->"), at);
            markers.Add(marker);
        }

        var parts = new List<string>();
        var rest = root;

        foreach (var marker in markers)
        {
            var before = rest.CloneNode(deep: true);
            RemoveFrom(Find(before, marker)!, keepMarker: false, after: true);
            parts.Add(before.InnerHtml);

            RemoveFrom(Find(rest, marker)!, keepMarker: false, after: false);
        }

        parts.Add(rest.InnerHtml);
        return parts;
    }

    /// <summary>Whether nothing that shows comes before <paramref name="child"/> inside <paramref name="parent"/>.</summary>
    private static bool StartsWith(HtmlNode parent, HtmlNode child)
    {
        foreach (var node in parent.ChildNodes)
        {
            if (node == child) return true;
            if (node.NodeType == HtmlNodeType.Comment) continue;
            if (!string.IsNullOrWhiteSpace(HtmlEntity.DeEntitize(node.InnerText))) return false;
            if (node.NodeType == HtmlNodeType.Element && node.Name is "img" or "image" or "svg" or "hr") return false;
        }

        return false;
    }

    private static HtmlNode? Find(HtmlNode root, string marker) =>
        root.Descendants().FirstOrDefault(n => n.NodeType == HtmlNodeType.Comment && ((HtmlCommentNode)n).Comment == $"<!--{marker}-->");

    /// <summary>
    /// Removes everything after the marker (<paramref name="after"/>) or before it, at every level up
    /// to the root, and the marker itself — leaving the elements it sat in.
    /// </summary>
    private static void RemoveFrom(HtmlNode marker, bool keepMarker, bool after)
    {
        var current = marker;

        while (current.ParentNode is { } parent)
        {
            var siblings = parent.ChildNodes.ToList();
            var at = siblings.IndexOf(current);

            var doomed = after ? siblings.Skip(at + 1) : siblings.Take(at);
            foreach (var node in doomed.ToList()) parent.RemoveChild(node);

            current = parent;
        }

        if (!keepMarker) marker.Remove();
    }
}
