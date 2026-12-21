using HistoryService.Journal;

public class JournalRecord
{
    public int Id { get; private set; }
    public int Day { get; set; }
    public int TeacherId { get; set; }
    public bool IsWasAsked { get; set; }

    ///public int JournalId { get; private set; }

    public Journal Journal { get; set; }

    public JournalRecord(int day, int teacherId, bool isWasAsked)
    {
        Day = day;
        TeacherId = teacherId;
        IsWasAsked = isWasAsked;
    }

}
