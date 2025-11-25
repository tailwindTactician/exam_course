using MiniLibraryExm.Data;
using My_project.Entity;

namespace My_project.servise_s;

using Microsoft.EntityFrameworkCore;

public class ModuleService : IModuleService
{
    private readonly ApplicationDbContext _context;

    public ModuleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Module>> GetByCourseIdAsync(int courseId)
    {
        return await _context.Modules
            .Where(m => m.CourseId == courseId)
            .ToListAsync();
    }

    public async Task<Module?> GetByIdAsync(int id)
    {
        return await _context.Modules
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Module> CreateAsync(Module module)
    {
        _context.Modules.Add(module);
        await _context.SaveChangesAsync();
        return module;
    }

    public async Task<Module> UpdateAsync(Module module)
    {
        _context.Modules.Update(module);
        await _context.SaveChangesAsync();
        return module;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var module = await _context.Modules.FindAsync(id);
        if (module == null) return false;
        _context.Modules.Remove(module);
        await _context.SaveChangesAsync();
        return true;
    }
}
