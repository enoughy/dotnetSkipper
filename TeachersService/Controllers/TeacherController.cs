using Microsoft.AspNetCore.Mvc;
using TeachersService.Dto;

namespace TeachersService.Controllers;

[ApiController]
[Route("")]
public class TeacherController : ControllerBase
{
    private readonly TeacherService _teacherService;

    public TeacherController(TeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    [HttpGet("/do-lesson")]
    public async Task<bool> DoLesson([FromBody] DoLessonDTO dto)
    {
        System.Console.WriteLine("DAY !!!!! " + dto.Day);
        return await _teacherService.Study(dto.StudentId, dto.Day, dto.StudentIsHere);
    }
}
