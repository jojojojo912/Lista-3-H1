using Microsoft.EntityFrameworkCore;
using Student.Models;

namespace Student.Data;

public class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
{
    public DbSet<Teacher> Teachers => Set<Teacher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Teacher");
            entity.HasKey(teacher => teacher.Id);
            entity.Property(teacher => teacher.Name).IsRequired().HasMaxLength(150);
            entity.Property(teacher => teacher.EMail).IsRequired().HasMaxLength(254);
            entity.Property(teacher => teacher.UrlLattes).HasMaxLength(500);
            entity.Property(teacher => teacher.DataAdmissao).IsRequired();
        });
    }
}
