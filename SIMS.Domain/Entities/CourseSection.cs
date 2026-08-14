namespace SIMS.Domain.Entities;

public class CourseSection : BaseEntity
{
    public Guid CourseId { get; set; }
    public Guid SemesterId { get; set; }
    public Guid? AssignedFacultyId { get; set; }

    // Navigation
    public virtual Course? Course { get; set; }
    public virtual Semester? Semester { get; set; }
    public virtual Faculty? AssignedFaculty { get; set; }
}
