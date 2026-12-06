using Student.Models;
using Student.Repositories;

namespace Student.Services;

public class TeacherService(ITeacherRepository repository) : ITeacherService
{
    public Task<Teacher> CreateAsync(Teacher teacher, CancellationToken cancellationToken = default) =>
        repository.AddAsync(teacher, cancellationToken);

    public Task<Teacher?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<Teacher>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<bool> UpdateAsync(int id, Teacher teacher, CancellationToken cancellationToken = default)
    {
        teacher.Id = id;
        return repository.UpdateAsync(teacher, cancellationToken);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);
}
