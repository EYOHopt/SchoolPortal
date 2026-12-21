using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Models.DTOs;
using SchoolPortal.Models.Entities;

namespace SchoolPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController: ControllerBase
{
    private static readonly List<Course> Courses = new List<Course>
    {
       new Course { Id = 1, Code = "CSC201", Title = "Data Structures", Units = 3 },
        new Course { Id = 2, Code = "CSC205", Title = "Database Systems", Units = 3 },
        new Course { Id = 3, Code = "MTH201", Title = "Linear Algebra", Units = 2 } 
    };

      [HttpGet]
    public IActionResult GetAllCourses()
    {
        var response = Courses.Select(course => ToResponse(course)).ToList();
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetCourseById(int id)
    {
        var course = Courses.FirstOrDefault(c => c.Id == id);

        if (course is null)
        {
            return NotFound(new { Message = $"Course {id} was not found." });
        }

        return Ok(ToResponse(course));
    }

    private static CourseResponse ToResponse(Course course)
    {
        return new CourseResponse
        {
            Id = course.Id,
            Code = course.Code,
            Title = course.Title,
            Units = course.Units
        };
    }
}