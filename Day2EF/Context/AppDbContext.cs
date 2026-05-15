using ConsoleApp1.Models;
using Day01.Models;
using Day2EF.Models;
using Microsoft.EntityFrameworkCore;
namespace SelfRelation.Context
{
    public class AppDbContext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-LV51JT0\\MOSTAFA;Database=ITI2;Trusted_Connection=True;TrustServerCertificate=True;");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Topic>().HasKey(t => t.Top_Id);
            modelBuilder.Entity<Course>().HasKey(c => c.Crs_Id);
            modelBuilder.Entity<Instructor>().HasKey(i => i.Ins_Id);
            modelBuilder.Entity<Department>().HasKey(d => d.Dept_Id);
            modelBuilder.Entity<Student>().HasKey(s => s.St_Id);
            modelBuilder.Entity<Stud_Course>().HasKey(sc => new { sc.St_Id, sc.Crs_Id });
            modelBuilder.Entity<Ins_Course>().HasKey(ic => new { ic.Ins_Id, ic.Crs_Id });



            modelBuilder.Entity<Course>()
                .HasOne(c => c.Topic)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.Top_Id);



            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.Dept_Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Supervisor)
                .WithMany()
                .HasForeignKey(s => s.St_super)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.Dept_Manager)
                .OnDelete(DeleteBehavior.NoAction);




            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.Dept_Id)
                .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<Stud_Course>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.St_Id);

            modelBuilder.Entity<Stud_Course>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.Crs_Id);




            modelBuilder.Entity<Ins_Course>()
                .HasOne(ic => ic.Instructor)
                .WithMany(i => i.InstructorCourses)
                .HasForeignKey(ic => ic.Ins_Id);

            modelBuilder.Entity<Ins_Course>()
                .HasOne(ic => ic.Course)
                .WithMany(c => c.InstructorCourses)
                .HasForeignKey(ic => ic.Crs_Id);



        }









        public DbSet<Topic> Topics { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Ins_Course> Ins_Courses { get; set; }



    }
}
