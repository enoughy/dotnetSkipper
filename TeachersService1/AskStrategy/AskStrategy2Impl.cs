namespace TeachersService1.AskStrategy;

using TeachersService1.Teacher;

public class AskStrategy2Impl : IAskStrategy
{
    public int Id { get; private set; }
    public int SubjectA { get; private set; }

    private AskStrategy2Impl() { }

    public AskStrategy2Impl(int subjectA)
    {
        SubjectA = subjectA;
    }

    public async override Task<bool> IsShouldAsk(int studentId, int day, Teacher teacher, IJournal journalTeacher)
    {
        if (await journalTeacher.WasAsked(day - 1, SubjectA))
        {
            return true;
        }
        return false;
    }
}
