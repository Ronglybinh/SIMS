using Microsoft.AspNetCore.Mvc;
using SIMS.Application.Interfaces;
using SIMS.Application.DTOs;
using SIMS.Domain.Entities;
using System.Security.Claims;

namespace SIMS.Web.ViewComponents;

public class FacultyCoursesViewComponent : ViewComponent
{
    private readonly IFacultyService _facultyService;

    public FacultyCoursesViewComponent(IFacultyService facultyService)
    {
        _facultyService = facultyService;
    }

    public class CourseWithStudents
    {
        public Course Course { get; set; } = new Course();
        public IEnumerable<CourseGradeDto> Students { get; set; } = new List<CourseGradeDto>();
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = ViewContext.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return View(new List<CourseWithStudents>());
        }

        var courses = await _facultyService.GetAssignedCoursesAsync(userId);
        var model = new List<CourseWithStudents>();
        foreach (var c in courses)
        {
            var students = await _faculty_service_safe_GetCourseGradesAsync(c.Id);
            model.Add(new CourseWithStudents { Course = c, Students = students });
        }

        return View(model);
    }

    // helper to call service and avoid throwing if service missing
    private async Task<IEnumerable<CourseGradeDto>> _faculty_service_safe_GetCourseGradesAsync(Guid courseId)
    {
        try
        {
            return await _facultyService.GetCourseGradesAsync(courseId);
        }
        catch
        {
            return new List<CourseGradeDto>();
        }
    }
}
