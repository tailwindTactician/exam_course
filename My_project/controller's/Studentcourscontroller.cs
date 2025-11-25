using My_project.Entity;

namespace My_project.controller_s;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentCoursesController : ControllerBase
{
    private readonly IStudentCourseService _service;

    public StudentCoursesController(IStudentCourseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetStudentCoursesAsync();
        return Ok(list);
    }

    [HttpGet("{studentId}/{courseId}")]
    public async Task<IActionResult> Get(int studentId, int courseId)
    {
        var sc = await _service.GetAsync(studentId, courseId);
        if (sc == null) return NotFound();
        return Ok(sc);
    }

    [HttpPost]
    public async Task<IActionResult> Enroll([FromBody] StudentCourse sc)
    {
        var created = await _service.EnrollAsync(sc);
        return CreatedAtAction(nameof(Get), new { studentId = created.StudentId, courseId = created.CourseId }, created);
    }

    [HttpPut("{studentId}/{courseId}")]
    public async Task<IActionResult> Update(int studentId, int courseId, [FromBody] StudentCourse sc)
    {
        if (studentId != sc.StudentId || courseId != sc.CourseId) return BadRequest();
        var updated = await _service.UpdateAsync(sc);
        return Ok(updated);
    }

    [HttpDelete("{studentId}/{courseId}")]
    public async Task<IActionResult> Delete(int studentId, int courseId)
    {
        var deleted = await _service.DeleteAsync(studentId, courseId);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
