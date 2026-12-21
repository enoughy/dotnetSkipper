namespace TeachersService.AskStrategy;

using TeachersService.Teacher;

public abstract class IAskStrategy
{
    public int Id { get; private set; }
    public string? Discriminator { get; set; }

    public abstract Task<bool> IsShouldAsk(int studentId, int day, Teacher teacher, IJournal journalTeacher);
}
