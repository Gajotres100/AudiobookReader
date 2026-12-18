using AudioBookReader.Core.Books;

namespace AudioBookReader.Core.Tests;

public class ChapterSplitTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "split-" + Guid.NewGuid().ToString("N"));

    public ChapterSplitTests() => Directory.CreateDirectory(_directory);

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private async Task<ExtractedBook> ExtractAsync(TestEpubBuilder builder) =>
        await new EpubTextExtractor().ExtractAsync(builder.WriteTo(Path.Combine(_directory, "book.epub")));

    /// <summary>A Calibre-style file: front matter, then three chapters as headings in one body, inside a wrapper.</summary>
    private Task<ExtractedBook> OneFileBookAsync() => ExtractAsync(new TestEpubBuilder()
        .Add("all", "Book", """
            <div class="calibre">
              <p>The Book. For my wife.</p>
              <p> </p>
              <h1 id="c1"><span>1.</span> Ruh-roh</h1>
              <p>Kevin woke early. The ship was <em>quiet</em>.</p>
              <h1 id="c2">2. Exploration</h1>
              <p>Bill <b>looked</b> at the map. It was wrong.</p>
              <div><h2 id="c3">3. Take Down</h2></div>
              <p>Nobody came that night.</p>
            </div>
            """));

    private static List<int> StartsOf(BookText text, params string[] headings) =>
        [.. headings.Select(h => text.PlainText.IndexOf(h, StringComparison.Ordinal))];

    [Fact]
    public async Task A_file_holding_several_chapters_becomes_one_document_per_chapter()
    {
        var book = await OneFileBookAsync();
        var text = book.Text;
        var split = ChapterSplit.ForReading(text, StartsOf(text, "1. Ruh-roh", "2. Exploration", "3. Take Down"));

        Assert.Equal(4, split.Spine.Count);
        Assert.StartsWith("The Book", split.PlainText[split.Spine[0].TextStart..].TrimStart());
        Assert.StartsWith("1. Ruh-roh", split.PlainText[split.Spine[1].TextStart..]);
        Assert.StartsWith("3. Take Down", split.PlainText[split.Spine[3].TextStart..]);
        Assert.Contains("Nobody came", split.Spine[3].Html);
        Assert.DoesNotContain("Kevin", split.Spine[3].Html);

        // Each part keeps the wrapper it sat in, and a heading nested in its own block moves whole.
        Assert.All(split.Spine, d => Assert.Contains("calibre", d.Html));
        Assert.Contains("<h2", split.Spine[3].Html);
        Assert.DoesNotContain("<h2", split.Spine[2].Html);
    }

    [Fact]
    public async Task Text_offsets_and_sentences_are_unchanged_and_each_sentence_is_in_its_document()
    {
        var text = (await OneFileBookAsync()).Text;
        var split = ChapterSplit.ForReading(text, StartsOf(text, "1. Ruh-roh", "2. Exploration", "3. Take Down"));

        Assert.Same(text.PlainText, split.PlainText);
        Assert.Equal(text.Sentences.Select(s => (s.Index, s.Start, s.End)), split.Sentences.Select(s => (s.Index, s.Start, s.End)));

        foreach (var sentence in split.Sentences)
        {
            var document = split.Spine[sentence.SpineIndex];
            Assert.Contains($"data-idx=\"{sentence.Index}\"", document.Html);
            Assert.Equal(document.Index, split.SpineAt(sentence.Start)!.Index);
        }

        Assert.Equal(text.Spine[0].TextStart, split.Spine[0].TextStart);
        Assert.Equal(text.Spine[^1].TextEnd, split.Spine[^1].TextEnd);
        Assert.All(split.Spine.Zip(split.Spine.Skip(1)), p => Assert.Equal(p.First.TextEnd, p.Second.TextStart));
    }

    [Fact]
    public async Task A_book_with_a_file_per_chapter_is_left_as_it_is()
    {
        var book = await ExtractAsync(new TestEpubBuilder()
            .Add("c1", "One", "<h1>One</h1><p>He woke early. It was cold.</p>")
            .Add("c2", "Two", "<h1>Two</h1><p>She knocked twice.</p>"));

        var split = ChapterSplit.ForReading(book.Text, book.Chapters.Select(c => c.TextStart ?? -1));

        Assert.Same(book.Text, split);
    }

    [Fact]
    public async Task The_same_book_is_cut_once()
    {
        var text = (await OneFileBookAsync()).Text;
        var starts = StartsOf(text, "2. Exploration");

        Assert.Same(ChapterSplit.ForReading(text, starts), ChapterSplit.ForReading(text, starts));
    }
}
