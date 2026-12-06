using Student.Models;

namespace Student.Repositories;

public interface ITeacherRepository
{
    Task<Teacher> AddAsync(Teacher teacher, CancellationToken cancellationToken = default);
    Task<Teacher?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Teacher>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Teacher teacher, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
