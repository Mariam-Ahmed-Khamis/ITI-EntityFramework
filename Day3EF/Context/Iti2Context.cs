using System;
using System.Collections.Generic;
using Day3EF.Models;
using Microsoft.EntityFrameworkCore;

namespace Day3EF.Context;

public partial class Iti2Context : DbContext
{
    public Iti2Context()
    {
    }

    public Iti2Context(DbContextOptions<Iti2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<InsCourse> InsCourses { get; set; }

    public virtual DbSet<Instructor> Instructors { get; set; }

    public virtual DbSet<StudCourse> StudCourses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server='DESKTOP-LV51JT0\\MOSTAFA';Database=ITI2;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CrsId);

            entity.HasIndex(e => e.TopId, "IX_Courses_Top_Id");

            entity.Property(e => e.CrsId).HasColumnName("Crs_Id");
            entity.Property(e => e.CrsDuration).HasColumnName("Crs_Duration");
            entity.Property(e => e.CrsName).HasColumnName("Crs_Name");
            entity.Property(e => e.TopId).HasColumnName("Top_Id");

            entity.HasOne(d => d.Top).WithMany(p => p.Courses).HasForeignKey(d => d.TopId);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId);

            entity.HasIndex(e => e.DeptManager, "IX_Departments_Dept_Manager");

            entity.Property(e => e.DeptId).HasColumnName("Dept_Id");
            entity.Property(e => e.DeptDesc).HasColumnName("Dept_Desc");
            entity.Property(e => e.DeptLocation).HasColumnName("Dept_Location");
            entity.Property(e => e.DeptManager).HasColumnName("Dept_Manager");
            entity.Property(e => e.DeptName).HasColumnName("Dept_Name");

            entity.HasOne(d => d.DeptManagerNavigation).WithMany(p => p.Departments).HasForeignKey(d => d.DeptManager);
        });

        modelBuilder.Entity<InsCourse>(entity =>
        {
            entity.HasKey(e => new { e.InsId, e.CrsId });

            entity.ToTable("Ins_Courses");

            entity.HasIndex(e => e.CrsId, "IX_Ins_Courses_Crs_Id");

            entity.Property(e => e.InsId).HasColumnName("Ins_Id");
            entity.Property(e => e.CrsId).HasColumnName("Crs_Id");

            entity.HasOne(d => d.Crs).WithMany(p => p.InsCourses).HasForeignKey(d => d.CrsId);

            entity.HasOne(d => d.Ins).WithMany(p => p.InsCourses).HasForeignKey(d => d.InsId);
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.HasKey(e => e.InsId);

            entity.HasIndex(e => e.DeptId, "IX_Instructors_Dept_Id");

            entity.Property(e => e.InsId).HasColumnName("Ins_Id");
            entity.Property(e => e.DeptId).HasColumnName("Dept_Id");
            entity.Property(e => e.InsDegree).HasColumnName("Ins_Degree");
            entity.Property(e => e.InsName).HasColumnName("Ins_Name");
            entity.Property(e => e.Salary).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Dept).WithMany(p => p.Instructors).HasForeignKey(d => d.DeptId);
        });

        modelBuilder.Entity<StudCourse>(entity =>
        {
            entity.HasKey(e => new { e.StId, e.CrsId });

            entity.ToTable("Stud_Courses");

            entity.HasIndex(e => e.CrsId, "IX_Stud_Courses_Crs_Id");

            entity.Property(e => e.StId).HasColumnName("St_Id");
            entity.Property(e => e.CrsId).HasColumnName("Crs_Id");

            entity.HasOne(d => d.Crs).WithMany(p => p.StudCourses).HasForeignKey(d => d.CrsId);

            entity.HasOne(d => d.St).WithMany(p => p.StudCourses).HasForeignKey(d => d.StId);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StId);

            entity.HasIndex(e => e.DeptId, "IX_Students_Dept_Id");

            entity.HasIndex(e => e.StSuper, "IX_Students_St_super");

            entity.Property(e => e.StId).HasColumnName("St_Id");
            entity.Property(e => e.DeptId).HasColumnName("Dept_Id");
            entity.Property(e => e.StAddress).HasColumnName("St_Address");
            entity.Property(e => e.StAge).HasColumnName("St_Age");
            entity.Property(e => e.StFname).HasColumnName("St_Fname");
            entity.Property(e => e.StLname).HasColumnName("St_Lname");
            entity.Property(e => e.StSuper).HasColumnName("St_super");

            entity.HasOne(d => d.Dept).WithMany(p => p.Students).HasForeignKey(d => d.DeptId);

            entity.HasOne(d => d.StSuperNavigation).WithMany(p => p.InverseStSuperNavigation).HasForeignKey(d => d.StSuper);
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(e => e.TopId);

            entity.Property(e => e.TopId).HasColumnName("Top_Id");
            entity.Property(e => e.TopName).HasColumnName("Top_Name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
