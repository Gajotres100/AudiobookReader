using AudioBookReader.Core.Servers;

namespace AudioBookReader.Core.Tests;

public class ServerBookSearchTests
{
    private static readonly ServerBook Bobiverse =
        new("1", "The Infinite Extent", "Dennis E. Taylor", 1, "epub", 30_000, "Bobiverse", "6");

    private static readonly ServerBook Croatian =
        new("2", "Čudnovate zgode šegrta Hlapića", "Ivana Brlić-Mažuranić", 1, null, 10_000);

    [Theory]
    [InlineData("infinite")]
    [InlineData("TAYLOR")]
    [InlineData("taylor extent")]
    [InlineData("bobiverse 6")]
    [InlineData("bobiverse #6")]
    [InlineData("  bob  ")]
    public void Finds_a_book_by_any_words_from_its_title_author_or_series(string query) =>
        Assert.True(ServerBookSearch.Matches(Bobiverse, query));

    [Theory]
    [InlineData("cudnovate")]
    [InlineData("segrta hlapica")]
    [InlineData("mazuranic")]
    [InlineData("Šegrt")]
    public void Ignores_accents_either_way(string query) =>
        Assert.True(ServerBookSearch.Matches(Croatian, query));

    [Fact]
    public void Matches_đ_typed_as_d() =>
        Assert.True(ServerBookSearch.Matches(Croatian with { Title = "Đurđica" }, "durdica"));

    [Theory]
    [InlineData("taylor hlapic")]
    [InlineData("expanse")]
    public void Every_word_has_to_be_there(string query) =>
        Assert.False(ServerBookSearch.Matches(Bobiverse, query));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void An_empty_search_matches_everything(string? query)
    {
        Assert.True(ServerBookSearch.IsEmpty(query));
        Assert.True(ServerBookSearch.Matches(Croatian, query));
    }
}
