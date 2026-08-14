using System;

namespace SIMS.Application.DTOs;

public class FacultyDto
{
    public Guid Id { get; set; }
    public string FacultyId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
}
