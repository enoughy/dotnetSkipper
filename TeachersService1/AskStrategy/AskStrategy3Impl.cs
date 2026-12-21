namespace TeachersService1.AskStrategy;

using TeachersService1.Teacher;

public class AskStrategy3Impl : IAskStrategy
{
    public int Id { get; private set; }
    public int SubjectA { get; private set; }
    public int SubjectB { get; private set; }

    private AskStrategy3Impl() { }

    public AskStrategy3Impl(int subjectA, int subjectB)
    {
        SubjectA = subjectA;
        SubjectB = subjectB;
    }
    public async override Task<bool> IsShouldAsk(int studentId, int day, Teacher teacher, IJournal journalTeacher)
    {
        if ((await journalTeacher.WasAsked(day - 1, SubjectA)
              && !await journalTeacher.WasAsked(day - 1, SubjectB))
            || (!await journalTeacher.WasAsked(day - 1, SubjectA)
              && (await journalTeacher.WasAsked(day - 1, SubjectB))))
        {
            return true;
        }
        return false;
    }
}
