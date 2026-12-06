using Microsoft.EntityFrameworkCore;
using StudentGradeTrackerMVCFinalExam.Models;

namespace StudentGradeTrackerMVCFinalExam.Data
{
    // AppDbContext is the bridge between C# and the PostgreSQL database.
    // It uses Entity Framework Core to run queries safely.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // These three properties represent the three tables
        public DbSet<User>    Users    { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Grade>   Grades   { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Student ID (student_code column) must be unique
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentCode)
                .IsUnique();

            // Username must be unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // One student has many grades; deleting a student deletes their grades
            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // A student cannot have two grades for the same subject
            modelBuilder.Entity<Grade>()
                .HasIndex(g => new { g.StudentId, g.Subject })
                .IsUnique();
        }
    }
}
