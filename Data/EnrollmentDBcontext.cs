using EFCOREPRACTICE.Models;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.EntityFrameworkCore;



namespace EFCOREPRACTICE.Data{
   public class EnrollmentDBcontext : DbContext {
    // program.cs se
        // public EnrollmentDBcontext(DbContextOption<EnrollmentDBcontext> options) : base(options)
        // {
             
        // }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){
              optionsBuilder.UseSqlite("Data Source=Enrollmentdb.db");
        }

        public DbSet<Student> Students {get; set;}
        public DbSet<Course> Courses {get; set;}
        public DbSet<Enrollment> Enrollments {get; set;}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Enrollment>(entity =>
    {
        entity.HasKey(e => e.Id);

        entity.HasOne(e => e.Student)
              .WithMany(s => s.Enrollments)
              .HasForeignKey(e => e.StudentId);

        

        entity.HasOne(e => e.Course)
              .WithMany(c => c.Enrollments)
              .HasForeignKey(e => e.CourseId);
    });
}
      
   }
}