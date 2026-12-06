using Student.Models;

namespace Student.Services;

public interface ITeacherService
{
    Task<Teacher> CreateAsync(Teacher teacher, CancellationToken cancellationToken = default);
    Task<Teacher?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Teacher>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, Teacher teacher, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
