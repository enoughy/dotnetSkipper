using Microsoft.AspNetCore.Mvc;

namespace StudentService.Controllers;


[ApiController]
[Route("")]
public class StudentController : ControllerBase
{
    // private ILogger<StudentController> _logger;
    //
    // StudentController(ILogger<StudentController> logger)
    // {
    //     _logger = logger;
    // }

    [HttpGet("/wantToSkip/{day:int}/{teacherId:int}")]
    public bool Get(int day, int teacherId)
    {
        return AskUser("Пропустить?");
    }

    [HttpGet("/wasExpeled")]
    public void wasExpeled()
    {

        Console.Write("YOU WAS EXPELLED!!!!!!!!!!!!");
        Environment.Exit(1);
    }

    private bool AskUser(string question)
    {
        Console.Write($"{question} (y/n): ");
        string? answer = Console.ReadLine()?.Trim().ToLower();

        return answer == "да" || answer == "y" || answer == "yes";
    }

}

