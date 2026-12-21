using TeachersService.AskStrategy;

namespace TeachersService.Teacher;

public class Teacher
{
    public int Id { get; private set; }
    public IAskStrategy _askStrategy { get; private set; }
    private IJournal _journalTeacher;
    public int SubId { get; private set; }

    private Teacher() { }

    public Teacher(IAskStrategy askStrategy, IJournal journalTeacher, int id)
    {
        _askStrategy = askStrategy;
        _journalTeacher = journalTeacher;
        SubId = id;
    }

    internal Teacher(IAskStrategy askStrategy, int id, IJournal journalTeacher)
    {
        _askStrategy = askStrategy;
        _journalTeacher = journalTeacher;
        Id = id;
    }

    public async Task<bool> IsShouldAsk(int student, int day)
    {
        return await _askStrategy.IsShouldAsk(student, day, this, _journalTeacher);

    }

    public void AskStudent(int student, int day)
    {
        _journalTeacher.AddRecord(day, SubId, true);
    }

    public void StudentWasntAsked(int student, int day)
    {
        _journalTeacher.AddRecord(day, Id, false);
    }

    public void ExpellStudent(int studentId, int day, ExpellClient expellClient)
    {
        _journalTeacher.AddRecord(day, Id, true);
        expellClient.Expell(studentId);
    }
}
