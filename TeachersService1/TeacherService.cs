using System.Threading.Tasks;
using TeachersService1.AskStrategy;
using TeachersService1.Teacher;

public class TeacherService
{

    private ILogger _logger;
    private ApplicationContext _dbContext;
    private JournalService service;

    public TeacherService(ILogger logger, ApplicationContext context)
    {
        _logger = logger;
        _dbContext = context;
    }

    public async Task Study(Teacher teacher, int studentId, int day)
    {
        bool studentIsHere = true;
        bool isShouldAsk = await teacher.IsShouldAsk(studentId, day);

        _logger.LogInformation($"studentIsHere:{studentIsHere}");
        if (studentIsHere && isShouldAsk)
        {
            //ask when student at Lesson
            _logger.LogInformation("Ask student");
            teacher.AskStudent(studentId, day);
            return;
        }

        if (studentIsHere && !isShouldAsk)
        {
            _logger.LogInformation("student was at Lesson but teacher dont ask");
            teacher.StudentWasntAsked(studentId, day);
            return;
        }

        if (!studentIsHere && !isShouldAsk)
        {
            _logger.LogInformation("student wasn't at Lesson but teacher dont ask");
            teacher.StudentWasntAsked(studentId, day);
            return;
        }
        teacher.ExpellStudent(studentId, day);
    }

    private Teacher GetTeacher()
    {
        var teacher = _dbContext.Teachers.Include(teacher => teacher._askStrategy).FirstOrDefault();
        {
            teacher = new Teacher(new AskStrategy1Impl(), service);
            _dbContext.Teachers.Add(teacher);
        }
        return teacher;
    }
}
