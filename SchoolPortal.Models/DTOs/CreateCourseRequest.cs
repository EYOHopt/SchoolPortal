namespace SchoolPortal.Models.DTOs;

public class CreateCourseRequest
{
    public string Code {get; set;} = string.Empty;
    public string Title {get; set;} = string.Empty;
    public int Units {get; set;}
}