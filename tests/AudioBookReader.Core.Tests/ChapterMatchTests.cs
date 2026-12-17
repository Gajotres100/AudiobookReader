using AudioBookReader.Core.Books;
using AudioBookReader.Core.Models;

namespace AudioBookReader.Core.Tests;

public class ChapterMatchTests
{
    [Theory]
    [InlineData("1.Ruh-roh", 1)]
    [InlineData("33. Spreading out", 33)]
    [InlineData("39, PAV Battle", 39)]
    [InlineData("52 Zeroing in", 52)]
    [InlineData("70 . Bobs Discuss", 70)]
    [InlineData("Chapter 34: Meetup", 34)]
    [InlineData("Poglavlje 7", 7)]
    [InlineData("034", 34)]
    public void A_title_s_leading_number_is_read(string title, int number) =>
        Assert.Equal(number, ChapterMatch.NumberOf(title));

    [Theory]
    [InlineData("Dedication")]
    [InlineData("Opening Credits")]
    [InlineData("2001st Night")]
    [InlineData("")]
    public void A_title_without_a_leading_number_has_none(string title) =>
        Assert.Null(ChapterMatch.NumberOf(title));

    private static readonly List<Chapter> Recording =
    [
        new() { Index = 0, Title = "Opening Credits", StartMs = 0 },
        new() { Index = 1, Title = "Introduction", StartMs = 30_000 },
        new() { Index = 34, Title = "Chapter 33: Spreading Out", StartMs = 12_500_000 },
        new() { Index = 35, Title = "Chapter 34: Meetup", StartMs = 12_766_431 },
    ];

    [Fact]
    public void The_recording_s_chapter_of_the_same_number_is_found_whatever_its_place_in_the_list()
    {
        Assert.Equal(12_500_000, ChapterMatch.Find("33. Spreading out", Recording)?.StartMs);
        Assert.Equal(12_766_431, ChapterMatch.Find("34. Meetup.", Recording)?.StartMs);
    }

    [Fact]
    public void Names_spelled_differently_still_match_on_the_number()
    {
        List<Chapter> recording = [new() { Index = 5, Title = "Chapter 03: Takedown", StartMs = 900_000 }];

        Assert.Equal(900_000, ChapterMatch.Find("3. Take Down", recording)?.StartMs);
    }

    [Fact]
    public void No_number_none_recorded_or_a_number_used_twice_is_not_a_match()
    {
        Assert.Null(ChapterMatch.Find("Dedication", Recording));
        Assert.Null(ChapterMatch.Find("12. Somewhere", Recording));

        List<Chapter> parts = [new() { Index = 0, Title = "Chapter 1", StartMs = 0 }, new() { Index = 9, Title = "Chapter 1", StartMs = 90_000 }];
        Assert.Null(ChapterMatch.Find("1. Again", parts));
    }

    [Fact]
    public void A_recording_that_only_numbers_its_chapters_matches_on_the_number()
    {
        List<Chapter> plain = [new() { Index = 0, Title = "Chapter 1", StartMs = 0 }, new() { Index = 1, Title = "Chapter 2", StartMs = 9_000 }];

        Assert.Equal(9_000, ChapterMatch.Find("2. The Road", plain)?.StartMs);
    }
}
