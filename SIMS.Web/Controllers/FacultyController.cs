using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using System.Security.Claims;

namespace SIMS.Web.Controllers;

[Authorize(Roles = "Faculty,Administrator")]
public class FacultyController : Controller
{
    private readonly IFacultyService _facultyService;
    private readonly ICourseService _courseService;

    public FacultyController(IFacultyService facultyService, ICourseService courseService)
    {
        _facultyService = facultyService;
        _courseService = courseService;
    }

    // View students for faculty by email. If email is null, use currently logged in user's email.
    public async Task<IActionResult> Students(string? email)
    {
        if (string.IsNullOrEmpty(email))
        {
            email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();
        }

        var students = await _facultyService.GetStudentsByFacultyEmailAsync(email);
        ViewBag.FacultyEmail = email;
        return View(students);
    }

    // Allow Administrators (and Faculty) to view full faculty directory explicitly
    public async Task<IActionResult> Directory()
    {
        var directory = await _courseService.GetFacultyDirectoryAsync();
        return View(directory);
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        // If the currently logged in email is the demo faculty account, show faculty directory layout
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (!string.IsNullOrEmpty(email) && email.Equals("faculty@sims.com", StringComparison.OrdinalIgnoreCase))
        {
            var directory = await _courseService.GetFacultyDirectoryAsync();
            return View("Directory", directory);
        }

        var courses = await _facultyService.GetAssignedCoursesAsync(userId);
        return View(courses);
    }

    public async Task<IActionResult> CourseGrades(Guid id)
    {
        var course = await _facultyService.GetCourseByIdAsync(id);
        if (course == null) return NotFound();

        var grades = await _facultyService.GetCourseGradesAsync(id);
        
        ViewBag.CourseTitle = course.Title;
        ViewBag.CourseCode = course.Code;
        ViewBag.CourseId = course.Id;

        return View(grades);
    }

    // Combined grade entry view: left = classes, right = students for selected class (AJAX)
    public async Task<IActionResult> GradeEntry()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var courses = await _facultyService.GetAssignedCoursesAsync(userId);
        return View(courses);
    }

    // Returns only the students table for a course (partial) - used by AJAX in GradeEntry
    public async Task<IActionResult> CourseGradesPartial(Guid id)
    {
        var course = await _facultyService.GetCourseByIdAsync(id);
        if (course == null) return NotFound();

        var grades = await _facultyService.GetCourseGradesAsync(id);

        ViewBag.CourseTitle = course.Title;
        ViewBag.CourseCode = course.Code;
        ViewBag.CourseId = course.Id;

        return PartialView("_CourseStudentsPartial", grades);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGrades(Guid courseId, List<CourseGradeUpdateDto> updates)
    {
        if (ModelState.IsValid)
        {
            await _facultyService.UpdateGradesAsync(updates);
            TempData["SuccessMessage"] = "Grades saved successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to save grades. Please check your inputs.";
        }

        return RedirectToAction(nameof(CourseGrades), new { id = courseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGrade(Guid enrollmentId, double? grade, Guid? courseId)
    {
        if (enrollmentId == Guid.Empty)
        {
            TempData["ErrorMessage"] = "Invalid enrollment.";
            if (courseId.HasValue) return RedirectToAction(nameof(CourseGrades), new { id = courseId.Value });
            return RedirectToAction(nameof(Index));
        }

        var update = new CourseGradeUpdateDto { EnrollmentId = enrollmentId, Grade = grade };
        await _facultyService.UpdateGradesAsync(new[] { update });
        TempData["SuccessMessage"] = "Grade saved.";

        if (courseId.HasValue) return RedirectToAction(nameof(CourseGrades), new { id = courseId.Value });
        return RedirectToAction(nameof(Index));
    }
}
