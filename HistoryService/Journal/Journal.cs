namespace HistoryService.Journal;

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.DependencyInjection;

public class Journal
{
    public int Id { get; private set; }

    public List<JournalRecord> DictionaryItems { get; private set; } = new List<JournalRecord>();

    public Journal() { }

    public bool WasAsked(int day, int teacherId)
    {
        var record = DictionaryItems.Find(item => item.Day == day && item.TeacherId == teacherId);

        if (record != null)
        {
            return record.IsWasAsked;
        }
        return false;
    }

    public void AddRecord(int day, int teacherId, bool wasAsked)
    {
        var existing = DictionaryItems.FirstOrDefault(x =>
            x.Day == day && x.TeacherId == teacherId
        );

        if (existing != null)
        {
            existing.IsWasAsked = wasAsked;
            return;
        }

        DictionaryItems.Add(new JournalRecord(day, teacherId, wasAsked));
    }
}
