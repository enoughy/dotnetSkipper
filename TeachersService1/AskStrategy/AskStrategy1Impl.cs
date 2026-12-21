namespace TeachersService1.AskStrategy;

using TeachersService1.Teacher;

public class AskStrategy1Impl : IAskStrategy
{
    public int Id { get; private set; }

    public async override Task<bool> IsShouldAsk(int studentId, int day, Teacher teacher, IJournal journalTeacher)
    {
        if (Random.Shared.Next(0, 2) == 1)
        {
            return true;
        }
        return false;
    }
}
