namespace My_project.Entity;

public class Module
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}

