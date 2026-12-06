using Microsoft.EntityFrameworkCore;
using Student.Data;
using Student.Models;

namespace Student.Repositories;

public class TeacherRepository(StudentDbContext db) : ITeacherRepository
{
    public async Task<Teacher> AddAsync(Teacher teacher, CancellationToken cancellationToken = default)
    {
        db.Teachers.Add(teacher);
        await db.SaveChangesAsync(cancellationToken);
        return teacher;
    }

    public Task<Teacher?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Teachers.AsNoTracking().FirstOrDefaultAsync(teacher => teacher.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Teacher>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Teachers.AsNoTracking().OrderBy(teacher => teacher.Id).ToListAsync(cancellationToken);

    public async Task<bool> UpdateAsync(Teacher teacher, CancellationToken cancellationToken = default)
    {
        if (!await db.Teachers.AnyAsync(item => item.Id == teacher.Id, cancellationToken))
            return false;

        db.Entry(teacher).State = EntityState.Modified;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var teacher = await db.Teachers.FindAsync([id], cancellationToken);
        if (teacher is null)
            return false;

        db.Teachers.Remove(teacher);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
