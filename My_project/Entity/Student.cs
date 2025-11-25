using System.ComponentModel.DataAnnotations;

namespace My_project.Entity;


public class Student
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;
    [MaxLength(50)]
    public string LastName { get; set; } = null!;
        [MaxLength(50)]
    public string? Email { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}


