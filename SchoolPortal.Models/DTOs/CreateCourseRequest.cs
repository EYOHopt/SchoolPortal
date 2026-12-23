using System.ComponentModel.DataAnnotations;

namespace SchoolPortal.Models.DTOs;

public class CreateCourseRequest
{
    [Required(ErrorMessage = "Course code is required.")]
    [StringLength(10, MinimumLength = 3, ErrorMessage = "Course code must be 3 to 10 characters.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course title is required.")]
    [StringLength(100, ErrorMessage = "Course title cannot be longer than 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Units must be between 1 and 6.")]
    public int Units { get; set; }
}