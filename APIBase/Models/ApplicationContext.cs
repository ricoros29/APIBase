using Microsoft.EntityFrameworkCore;

namespace Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext()
        {
        }

        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Student>().HasData(
            //    new Student
            //    {
            //        Id = 1,
            //        FirstName = "John",
            //        LastName = "Doe",
            //        Address = "123 Main St",
            //    },
            //    new Student
            //    {
            //        Id = 2,
            //        FirstName = "Jane",
            //        LastName = "Doe",
            //        Address = "456 Oak St",
            //    }
            //);

            //modelBuilder.Entity<Course>().HasData(
            //    new Course
            //    {
            //        Id = 1,
            //        Name = ".Net",
            //    },
            //    new Course
            //    {
            //        Id = 2,
            //        Name = "React",
            //    }
            //    ,
            //    new Course
            //    {
            //        Id = 3,
            //        Name = "Blazor",
            //    }
            //);
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
    }

    public class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

}
