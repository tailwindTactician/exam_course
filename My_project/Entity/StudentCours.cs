namespace My_project.Entity;

public class StudentCourse
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public DateTime EnrollmentDate { get; set; }
    public double? Grade { get; set; }
    public string Status { get; set; } = "Active";
}
