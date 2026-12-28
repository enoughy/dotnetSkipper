namespace HistoryService.HistoryAppService;

using HistoryService.Dto;
using HistoryService.Journal;
using Microsoft.EntityFrameworkCore;

public class HistoryAppService
{
    private readonly ApplicationContext _dbContext;
    private ILogger _logger;
    private const int TeachersCount = 6;

    public HistoryAppService(ApplicationContext dbContext, ILogger<HistoryAppService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SaveRecordAsync(
        HistoryDTO request,
        CancellationToken cancellationToken = default
    )
    {
        _logger.LogInformation(
            "Received record: Day={Day}, TeacherId={TeacherId}",
            request.Day,
            request.TeacherId
        );
        var journal = await GetJournalAsync(cancellationToken);

        journal.AddRecord(request.Day, request.TeacherId, request.WasAsked);

        _logger.LogInformation("Record successfully saved to database");

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> IsDayCompletedAsync(
        int day,
        CancellationToken cancellationToken = default
    )
    {
        int count = await _dbContext
            .JournalRecords.Where(x => x.Day == day)
            .Select(x => x.TeacherId)
            .Distinct()
            .CountAsync(cancellationToken);

        _logger.LogInformation(
            "Day {Day}: {Count}/{Expected} teachers processed.",
            day,
            count,
            TeachersCount
        );

        return count == TeachersCount;
    }

    public async Task<HistoryDTO?> GetRecordAsync(
        int day,
        int teacherId,
        CancellationToken cancellationToken = default
    )
    {
        if (day <= 0)
        {
            return new HistoryDTO(day, teacherId, false);
        }

        var record = await _dbContext
            .JournalRecords.AsNoTracking()
            .Where(x => x.Day == day && x.TeacherId == teacherId)
            .Select(x => new HistoryDTO(x.Day, x.TeacherId, x.IsWasAsked))
            .SingleOrDefaultAsync(cancellationToken);

        return record;
    }

    private async Task<Journal> GetJournalAsync(CancellationToken cancellationToken)
    {
        var journal = await _dbContext
            .Journal.Include(j => j.DictionaryItems)
            .FirstOrDefaultAsync(cancellationToken);

        if (journal == null)
        {
            journal = new Journal();

            _dbContext.Journal.Add(journal);
        }

        return journal;
    }
}
