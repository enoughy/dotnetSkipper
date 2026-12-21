using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TeachersService.AskStrategy;
using TeachersService.Teacher;

public class TeacherService
{

    private ILogger _logger;
    private ApplicationContext _dbContext;
    private JournalClient service;
    private ExpellClient _expellClient;
    private InstanceInfo _instanceInfo;

    public TeacherService(ILogger<TeacherService> logger, ApplicationContext context, ExpellClient expellClient, JournalClient journalClient, InstanceInfo instanceInfo)
    {
        _logger = logger;
        _dbContext = context;
        _expellClient = expellClient;
        service = journalClient;
        _instanceInfo = instanceInfo;
    }

    public async Task<bool> Study(int studentId, int day, bool studentIsHere)
    {
        var teacher = GetTeacher();
        bool isShouldAsk = await teacher.IsShouldAsk(studentId, day);

        _logger.LogInformation($"studentIsHere:{studentIsHere}");
        if (studentIsHere && isShouldAsk)
        {
            //ask when student at Lesson
            _logger.LogInformation("Ask student");
            teacher.AskStudent(studentId, day);
            return true;
        }

        if (studentIsHere && !isShouldAsk)
        {
            _logger.LogInformation("student was at Lesson but teacher dont ask");
            teacher.StudentWasntAsked(studentId, day);
            return false;
        }

        if (!studentIsHere && !isShouldAsk)
        {
            _logger.LogInformation("student wasn't at Lesson but teacher dont ask");
            teacher.StudentWasntAsked(studentId, day);
            return false;
        }
        //teacher.ExpellStudent(studentId, day, _expellClient);
        return true;
    }

    private Teacher GetTeacher()
    {
        var teacher = _dbContext.Teachers.Include(t => t._askStrategy).FirstOrDefault();
        {
            teacher = new Teacher(CreateRandomAskStrategy(), service, _instanceInfo.Id);
            _dbContext.Teachers.Add(teacher);
        }
        return teacher;
    }

    private IAskStrategy CreateRandomAskStrategy()
    {
        Random random = new Random();
        int strategyNumber = random.Next(1, 4);

        int subjectA = random.Next(0, 6);
        int subjectB = random.Next(0, 6 - 1);

        if (subjectB >= subjectA)
        {
            subjectB++;
        }


        return strategyNumber switch
        {
            1 => new AskStrategy1Impl(),
            2 => new AskStrategy2Impl(subjectA),
            3 => new AskStrategy3Impl(subjectA, subjectB),
            _ => throw new InvalidOperationException()
        };
    }
}
