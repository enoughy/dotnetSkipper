namespace TeachersService.Dto;

public record TeacherAnswer(bool Asked) { }

public record DoLessonDTO(int Day, int StudentId, bool StudentIsHere) { }
