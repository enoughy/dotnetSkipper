public interface IJournal
{
    Task AddRecord(
        int day,
        int teacherId,
        bool wasAsked,
        CancellationToken cancellationToken = default
    );

    Task<bool> WasAsked(int day, int teacherId, CancellationToken cancellationToken = default);
}
