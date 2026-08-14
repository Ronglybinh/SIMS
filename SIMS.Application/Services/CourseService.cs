using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;

    public CourseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
    {
        var courses = await _unitOfWork.Repository<Course>().GetAllAsync();
        var depts = await _unitOfWork.Repository<Department>().GetAllAsync();
        
        return courses.Select(c => new CourseDto
        {
            Id = c.Id,
            Code = c.Code,
            Title = c.Title,
            Credits = c.Credits,
            DepartmentName = depts.FirstOrDefault(d => d.Id == c.DepartmentId)?.Name ?? "N/A",
            AssignedFacultyName = c.AssignedFacultyId != null ? "Assigned" : "Unassigned"
        });
    }

    public async Task<Course?> GetCourseByIdAsync(Guid id)
    {
        return await _unitOfWork.Repository<Course>().GetByIdAsync(id);
    }

    public async Task<bool> CreateCourseAsync(CreateCourseDto dto)
    {
        var course = new Course
        {
            Code = dto.Code,
            Title = dto.Title,
            Description = dto.Description,
            Credits = dto.Credits,
            DepartmentId = dto.DepartmentId,
            AssignedFacultyId = dto.AssignedFacultyId,
            PrerequisiteCourseId = dto.PrerequisiteCourseId
        };

        await _unitOfWork.Repository<Course>().AddAsync(course);
        var result = await _unitOfWork.CompleteAsync();
        return result > 0;
    }

    public async Task<bool> UpdateCourseAsync(UpdateCourseDto dto)
    {
        var course = await _unitOfWork.Repository<Course>().GetByIdAsync(dto.Id);
        if (course == null) return false;

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Credits = dto.Credits;
        course.DepartmentId = dto.DepartmentId;
        course.AssignedFacultyId = dto.AssignedFacultyId;
        course.PrerequisiteCourseId = dto.PrerequisiteCourseId;

        _unitOfWork.Repository<Course>().Update(course);
        var result = await _unitOfWork.CompleteAsync();
        return result > 0;
    }

    public async Task<bool> DeleteCourseAsync(Guid id)
    {
        var course = await _unitOfWork.Repository<Course>().GetByIdAsync(id);
        if (course == null) return false;

        _unitOfWork.Repository<Course>().Remove(course);
        var result = await _unitOfWork.CompleteAsync();
        return result > 0;
    }

    public async Task<IEnumerable<Department>> GetDepartmentsAsync()
    {
        return await _unitOfWork.Repository<Department>().GetAllAsync();
    }

    public async Task<IEnumerable<Faculty>> GetFacultiesAsync()
    {
        return await _unitOfWork.Repository<Faculty>().GetAllAsync();
    }

    public async Task<IEnumerable<CourseClassDto>> GetCourseClassesAsync(Guid courseId)
    {
        var enrollments = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.CourseId == courseId)).ToList();
        if (!enrollments.Any()) return Enumerable.Empty<CourseClassDto>();

        var semesters = await _unitOfWork.Repository<Semester>().GetAllAsync();

        var grouped = enrollments
            .GroupBy(e => e.SemesterId)
            .Select(g => new CourseClassDto
            {
                SemesterId = g.Key,
                SemesterName = semesters.FirstOrDefault(s => s.Id == g.Key)?.Name ?? "N/A",
                EnrollmentCount = g.Count()
            });

        return grouped;
    }

    public async Task<IEnumerable<CourseSectionDto>> GetCourseSectionsAsync(Guid courseId)
    {
        var sections = (await _unitOfWork.Repository<CourseSection>().FindAsync(s => s.CourseId == courseId)).ToList();
        var semesters = await _unitOfWork.Repository<Semester>().GetAllAsync();
        var faculties = await _unitOfWork.Repository<Faculty>().GetAllAsync();
        var users = await _unitOfWork.Repository<AppUser>().GetAllAsync();

        var result = sections.Select(s => {
            var faculty = faculties.FirstOrDefault(f => f.Id == s.AssignedFacultyId);
            var email = string.Empty;
            if (faculty != null)
            {
                var user = users.FirstOrDefault(u => u.Id == faculty.UserId);
                email = user?.Email ?? string.Empty;
            }

            return new CourseSectionDto
            {
                Id = s.Id,
                CourseId = s.CourseId,
                SemesterId = s.SemesterId,
                SemesterName = semesters.FirstOrDefault(x => x.Id == s.SemesterId)?.Name ?? "N/A",
                AssignedFacultyId = s.AssignedFacultyId,
                AssignedFacultyEmail = email
            };
        });

        return result;
    }

    public async Task<IEnumerable<FacultyDto>> GetFacultyDirectoryAsync()
    {
        var faculties = (await _unitOfWork.Repository<Faculty>().GetAllAsync()).ToList();
        if (!faculties.Any()) return Enumerable.Empty<FacultyDto>();

        var users = await _unitOfWork.Repository<AppUser>().GetAllAsync();
        var departments = await _unitOfWork.Repository<Department>().GetAllAsync();

        var result = faculties.Select(f => {
            var user = users.FirstOrDefault(u => u.Id == f.UserId);
            var dept = departments.FirstOrDefault(d => d.Id == f.DepartmentId);
            return new FacultyDto
            {
                Id = f.Id,
                FacultyId = f.FacultyId,
                Title = f.Title,
                FullName = user != null ? $"{user.FirstName} {user.LastName}".Trim() : string.Empty,
                Email = user?.Email ?? string.Empty,
                Department = dept?.Name ?? string.Empty,
                HireDate = f.HireDate
            };
        });

        return result;
    }

    public async Task<bool> AssignFacultyToSectionAsync(Guid courseId, Guid semesterId, Guid? facultyId)
    {
        // find existing section
        var repo = _unitOfWork.Repository<CourseSection>();
        var existing = (await repo.FindAsync(s => s.CourseId == courseId && s.SemesterId == semesterId)).FirstOrDefault();

        if (existing == null)
        {
            var section = new CourseSection
            {
                CourseId = courseId,
                SemesterId = semesterId,
                AssignedFacultyId = facultyId
            };
            await repo.AddAsync(section);
        }
        else
        {
            existing.AssignedFacultyId = facultyId;
            repo.Update(existing);
        }

        var result = await _unitOfWork.CompleteAsync();
        return result > 0;
    }
}
