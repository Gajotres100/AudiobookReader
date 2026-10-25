namespace AudioBookReader.App.Services;

/// <summary>
/// Which of a book's two places moved last: the page read, or the voice heard.
///
/// A book reopens at whichever is newer. The reader notes the page as newer when it saves a page
/// read in silence, and the voice as newer when it saves while following. Listening anywhere else —
/// the player, the lock screen, the car — moves only the voice, and used to leave the reader's last
/// note standing: a page closed at the end of chapter five outranked two hours of listening since,
/// and the book reopened in chapter five with the voice in chapter seven.
/// </summary>
public static class ReadingPlace
{
    public static string PageNewerKey(int bookId) => $"reader.pageNewer.{bookId}";

    /// <summary>The voice moved — played on, or was sent somewhere — after the page was last saved.</summary>
    public static void VoiceMoved(int bookId) => Preferences.Default.Set(PageNewerKey(bookId), false);
}
