namespace My_project.Entity;

public interface IStudentCourseService
{
    Task<IEnumerable<StudentCourse>> GetStudentCoursesAsync();
    Task<StudentCourse?> GetAsync(int studentId, int courseId);
    Task<StudentCourse> EnrollAsync(StudentCourse sc);
    Task<StudentCourse> UpdateAsync(StudentCourse sc);
    Task<bool> DeleteAsync(int studentId, int courseId);
}
