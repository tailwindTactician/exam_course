using My_project.Entity;

namespace My_project.controller_s;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ModulesController : ControllerBase
{
    private readonly IModuleService _service;

    public ModulesController(IModuleService service)
    {
        _service = service;
    }

    [HttpGet("course/{courseId}")]
    public async Task<IActionResult> GetByCourseId(int courseId)
    {
        var modules = await _service.GetByCourseIdAsync(courseId);
        return Ok(modules);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var module = await _service.GetByIdAsync(id);
        if (module == null) return NotFound();
        return Ok(module);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Module module)
    {
        var created = await _service.CreateAsync(module);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Module module)
    {
        if (id != module.Id) return BadRequest();
        var updated = await _service.UpdateAsync(module);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
