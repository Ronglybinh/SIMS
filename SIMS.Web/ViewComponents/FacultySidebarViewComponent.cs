using Microsoft.AspNetCore.Mvc;
using SIMS.Application.Interfaces;
using SIMS.Application.DTOs;
using SIMS.Domain.Entities;
using System.Security.Claims;

namespace SIMS.Web.ViewComponents;

public class FacultySidebarViewComponent : ViewComponent
{
    private readonly IFacultyService _facultyService;

    public FacultySidebarViewComponent(IFacultyService facultyService)
    {
        _facultyService = facultyService;
    }

    public class SidebarModel
    {
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<StudentDto> Students { get; set; } = new List<StudentDto>();
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = ViewContext.HttpContext.User;
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = user.FindFirstValue(ClaimTypes.Email);

        var model = new SidebarModel();
        if (!string.IsNullOrEmpty(userId))
        {
            model.Courses = await _facultyService.GetAssignedCoursesAsync(userId);
        }

        if (!string.IsNullOrEmpty(email))
        {
            model.Students = await _facultyService.GetStudentsByFacultyEmailAsync(email);
        }

        return View(model);
    }
}
