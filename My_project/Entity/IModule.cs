namespace My_project.Entity;

public interface IModuleService
{
    Task<IEnumerable<Module>> GetByCourseIdAsync(int courseId);
    Task<Module?> GetByIdAsync(int id);
    Task<Module> CreateAsync(Module module);
    Task<Module> UpdateAsync(Module module);
    Task<bool> DeleteAsync(int id);
}
