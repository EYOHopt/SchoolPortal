namespace SchoolPortal.Models.Entities;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set;} = string.Empty;
    public int Units { get; set; }
}