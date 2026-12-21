public class SemesterData
{
    public int Id { get; private set; }
    public int CurrentDay { get; set; }

    private SemesterData() { }

    public SemesterData(int currentDay)
    {
        CurrentDay = currentDay;
    }
}
