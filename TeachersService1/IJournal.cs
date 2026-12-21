
public interface IJournal
{
    public void AddRecord(int day, int teacherId, bool wasAsked);
    public Task<bool> WasAsked(int teacherId, int Day);
}
