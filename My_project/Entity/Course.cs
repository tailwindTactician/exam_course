namespace My_project.Entity;


public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Level { get; set; }
    public string? Duration { get; set; }
    public ICollection<Module> Modules { get; set; } = new List<Module>();
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}

