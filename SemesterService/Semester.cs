using Microsoft.Extensions.Logging;
using SharedMessaging;

public class Semester
{
    private const int TeachersCount = 6;
    private const int daysCount = 100;
    private const int lessonsCount = 6;
    private bool notSkipday = true;
    private readonly HistoryQueuePublisher _historyPublisher;
    private readonly HistoryCompletionWaiter _completionWaiter;

    //private List<Teacher> _teachers;
    private TeacherClient _teacherClient;
    private StudentClient _studentClient;
    ILogger _logger;
    private ApplicationContext _applicationContext;

    public Semester(
        ILogger<Semester> logger,
        StudentClient studentClient,
        TeacherClient teacherClient,
        ApplicationContext applicationContext,
        HistoryQueuePublisher historyPublisher,
        HistoryCompletionWaiter completionWaiter
    )
    {
        _logger = logger;
        _studentClient = studentClient;
        _teacherClient = teacherClient;
        _applicationContext = applicationContext;

        _historyPublisher = historyPublisher;
        _completionWaiter = completionWaiter;
    }

    // private void PrintStudentStatistic(Student student)
    // {
    //     _logger.LogInformation("===== Statistic =====");
    //     _logger.LogInformation($"All sutisfy - {student.Satisfy}");
    //     double averageSutisfPerDay = student.SatisfactionHistory.Average(day => day.Sutisfy);
    //     _logger.LogInformation($"Average sutisfy per day - {averageSutisfPerDay}");
    // }

    private static bool isLoadDataFromBaseQuestion()
    {
        string cr = Console.ReadLine() ?? "";
        if (cr == "y")
        {
            return true;
        }
        return false;
    }

    private SemesterData CreateOrGetSemesterData()
    {
        var semesterData = _applicationContext.SemesterDatas.FirstOrDefault();

        if (semesterData == null)
        {
            semesterData = new SemesterData(1);

            _applicationContext.SemesterDatas.Add(semesterData);
            _applicationContext.SaveChanges();
        }

        return semesterData;
    }

    public async Task Studing(
        List<Teacher> _teachers,
        CancellationToken cancellationToken = default
    )
    {
        var _semesterData = CreateOrGetSemesterData();
        while (_semesterData.CurrentDay <= daysCount)
        {
            _logger.LogInformation($"=========== day {_semesterData.CurrentDay} ==========");

            foreach (var teacher in _teachers)
            {
                _logger.LogInformation($"****** Teacher ID: {teacher.ID} ******");
                bool studentIsHere = !await _studentClient.StudentWantToSkip(
                    _semesterData.CurrentDay,
                    teacher.ID
                );

                bool isTeacherWantToAsk = await _teacherClient.TeacherWantToAsk(
                    _semesterData.CurrentDay,
                    teacher,
                    studentIsHere
                );

                if (isTeacherWantToAsk)
                {
                    if (!studentIsHere)
                    {
                        //expell
                        _studentClient.StudentWasExpeled();
                        _logger.LogInformation("student was expelled");
                        Environment.Exit(1);
                    }

                    _logger.LogInformation("student was asked");
                    continue;
                }

                _logger.LogInformation("student wasnt asked");
            }

            _logger.LogInformation("Student eat");
            //_student.Eat(_semesterData.Day);
            //new day
            _logger.LogInformation("conf");
            await _completionWaiter.WaitForDayProcessedAsync(
                _semesterData.CurrentDay,
                cancellationToken
            );

            _logger.LogInformation(
                $"History for day {_semesterData.CurrentDay} completely processed."
            );
            _logger.LogInformation($"Day {_semesterData.CurrentDay} successfully processed.");

            _semesterData.CurrentDay++;

            await _applicationContext.SaveChangesAsync(cancellationToken);

            if (notSkipday)
            {
                string cr = Console.ReadLine() ?? "";
                if (cr == "skip")
                {
                    notSkipday = false;
                }
            }
            _logger.LogInformation("\n\n");
        }
        //PrintStudentStatistic(_student);
        //return _student.Satisfy;
    }
}
