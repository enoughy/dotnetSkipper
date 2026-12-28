using TeachersService;
using TeachersService.AskStrategy;

namespace TeachersService.Teacher;

public class Teacher
{
    public int Id { get; private set; }
    public IAskStrategy _askStrategy { get; private set; }
    private IJournal _journalTeacher;
    public int SubId { get; private set; }

    private Teacher() { }

    public Teacher(IAskStrategy askStrategy, int id)
    {
        _askStrategy = askStrategy;
        SubId = id;
    }

    public async Task<bool> IsShouldAsk(int student, int day, IJournal _journalTeacher)
    {
        return await _askStrategy.IsShouldAsk(student, day, this, _journalTeacher);
    }

    public async Task AskStudent(int student, int day, IJournal _journalTeacher)
    {
        await _journalTeacher.AddRecord(day, Id, true);
    }

    public async Task StudentWasntAsked(int student, int day, IJournal _journalTeacher)
    {
        await _journalTeacher.AddRecord(day, Id, false);
    }

    public async Task ExpellStudent(
        int studentId,
        int day,
        ExpellClient expellClient,
        IJournal _journalTeacher
    )
    {
        await _journalTeacher.AddRecord(day, Id, true);
        expellClient.Expell(studentId);
    }
}
