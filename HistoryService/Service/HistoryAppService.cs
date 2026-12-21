namespace HistoryService.HistoryAppService;

using Microsoft.EntityFrameworkCore;
using HistoryService.Journal;
using HistoryService.Dto;

public class HistoryAppService
{
    private ApplicationContext _dbContext;

    public HistoryAppService(ApplicationContext dbContext)
    {
        _dbContext = dbContext;
    }

    public HistoryDTO getRecord(int day, int teacherId)
    {
        var journal = GetJournal();

        var wasAsked = journal.WasAsked(day, teacherId);

        return new HistoryDTO(day, teacherId, wasAsked);
    }

    public void SaveRecord(HistoryDTO request)
    {
        var Journal = GetJournal();

        Journal.AddRecord(request.Day, request.TeacherId, request.WasAsked);

        _dbContext.SaveChanges();
    }
    private Journal GetJournal()
    {
        var journal = _dbContext.Journal.Include(j => j.DictionaryItems).FirstOrDefault();

        if (journal == null)
        {
            journal = new Journal();
            _dbContext.Journal.Add(journal);
        }
        return journal;
    }
}
