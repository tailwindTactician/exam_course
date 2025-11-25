using MiniLibraryExm.Data;
using My_project.Entity;

namespace My_project.servise_s;

using Microsoft.EntityFrameworkCore;

public class StudentCourseService : IStudentCourseService
{
    private readonly ApplicationDbContext _context;

    public StudentCourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StudentCourse>> GetStudentCoursesAsync()
    {
        return await _context.StudentCourses
            .Include(sc => sc.Student)
            .Include(sc => sc.Course)
            .ToListAsync();
    }

    public async Task<StudentCourse?> GetAsync(int studentId, int courseId)
    {
        return await _context.StudentCourses
            .Include(sc => sc.Student)
            .Include(sc => sc.Course)
            .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);
    }

    public async Task<StudentCourse> EnrollAsync(StudentCourse sc)
    {
        _context.StudentCourses.Add(sc);
        await _context.SaveChangesAsync();
        return sc;
    }

    public async Task<StudentCourse> UpdateAsync(StudentCourse sc)
    {
        _context.StudentCourses.Update(sc);
        await _context.SaveChangesAsync();
        return sc;
    }

    public async Task<bool> DeleteAsync(int studentId, int courseId)
    {
        var sc = await _context.StudentCourses
            .FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId);
        if (sc == null) return false;
        _context.StudentCourses.Remove(sc);
        await _context.SaveChangesAsync();
        return true;
    }
}
