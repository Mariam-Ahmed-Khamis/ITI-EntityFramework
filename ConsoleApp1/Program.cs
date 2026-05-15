using Azure;
using ConsoleApp1.Context;
using Day01.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region part1

            //AppDbContext db = new AppDbContext();

            //db.Database.EnsureDeleted();
            //db.Database.EnsureCreated();


            ///// 1.Insert 5 Departments.

            //Department d1 = new Department { Name = "IT" };
            //Department d2 = new Department { Name = "UI" };
            //Department d3 = new Department { Name = "SD" };
            //Department d4 = new Department { Name = "Mob" };
            //Department d5 = new Department { Name = "OS" };

            //db.AddRange(d1, d2, d3, d4, d5);
            //db.SaveChanges();



            ///// 2. Insert 10 Students 

            //Student e1 = new Student { Name = "Ahmed", Age = 25, Salary = 6000, DeptId = 1 }; 
            //Student e2 = new Student { Name = "Mona", Age = 35, Salary = 4500, DeptId = 1 }; 
            //Student e3 = new Student { Name = "Mariam", Age = 22, Salary = 30000, DeptId = 2 }; 
            //Student e4 = new Student { Name = "Sara", Age = 31, Salary = 5500, DeptId = 2 }; 
            //Student e5 = new Student { Name = "Ziad", Age = 28, Salary = 4200, DeptId = 3 }; 
            //Student e6 = new Student { Name = "Hoda", Age = 25, Salary = 3800, DeptId = 3 }; 
            //Student e7 = new Student { Name = "Omar", Age = 40, Salary = 7000, DeptId = 4 }; 
            //Student e8 = new Student { Name = "Nour", Age = 20, Salary = 4800, DeptId = 4 }; 
            //Student e9 = new Student { Name = "Fady", Age = 29, Salary = 5200, DeptId = 5 }; 
            //Student e10 = new Student { Name = "Amira", Age = 33, Salary = 4100, DeptId = 1 }; 

            //db.Students.AddRange(e1, e2, e3, e4, e5, e6, e7, e8, e9, e10);
            //db.SaveChanges();




            ///// 3.Display all Students.

            //var allStudents1 = db.Students;
            //foreach (var item in allStudents1)
            //{
            //    Console.WriteLine(item);
            //}



            ////// 4.Display all Departments.

            //var allDepartments1 = db.Departments;
            //foreach (var item in allDepartments1)
            //{
            //    Console.WriteLine(item);
            //}



            /// 5.	Display Students With Department Name. [Using Include]

            //var allStudents2 = db.Students.Include(e => e.Department);
            //foreach (var item in allStudents2)
            //{
            //    Console.WriteLine(item);
            //}


            ///// 6.Display Students With Department Name in Department Id = 1. [Using Include]

            //var allStudents3 = db.Students.Include(e => e.Department).Where(e => e.DeptId==1);
            //foreach (var item in allStudents3)
            //{
            //    Console.WriteLine(item);
            //}


            ///// 7.Display all Students with DeptId =1 OrderBy Name descending.

            //var allStudents4 = db.Students.Where(e => e.DeptId == 1).OrderByDescending(e => e.Name);
            //foreach (var item in allStudents4)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion



            #region part2

            ///// 1.Display all Student using LINQ Query Expression.

            //var q1 = from s in db.Students select s;
            //foreach (var item in q1)
            //{
            //    Console.WriteLine(item);
            //}


            ////// 2.Display all Student using LINQ Method Syntax [fluent syntax].

            //var q2 = db.Students.Where(e=>true);

            //foreach (var item in q2)
            //{
            //    Console.WriteLine(item);
            //}


            ///// 3.Display all Students with Age > 30 using LINQ Query Expression.

            //var q3 = from s in db.Students
            //                  where s.Age > 30
            //                  select s;

            //foreach (var item in q3)
            //{
            //    Console.WriteLine(item);
            //}


            ///// 4.Display all Students with Salary < 5000 using LINQ Method Syntax [fluent syntax].

            //var q4 = db.Students.Where(s => s.Salary < 5000);

            //foreach (var item in q4)
            //{
            //    Console.WriteLine(item);
            //}



            ///// 5.Display all Students with DepartmentId = 1 and salary > 4000 OrderBy Name descending using LINQ Query Expression.

            //var q5 = from s in db.Students
            //         where s.DeptId == 1 && s.Salary > 4000
            //         orderby s.Name descending
            //         select s;


            //foreach (var item in q5)
            //{
            //    Console.WriteLine(item);
            //}



            ///// 7.Find First Student with Salary more than 5000.  Hint: (using First and FirstOrDefault)


            //var q7 = db.Students.First(s => s.Salary > 5000);
            //Console.WriteLine(q7);

            //var q77 = db.Students.FirstOrDefault(s => s.Salary > 5000);
            //Console.WriteLine(q77);




            ///// 8.	Find Last Student in Department number 10.  Hint: (using Last and LastOrDefault)


            //var q8 = db.Students.Where(s => s.DeptId == 10).LastOrDefault();    //// error
            //Console.WriteLine(q8);


            //var q88 = db.Students.Where(s => s.DeptId == 10).OrderBy(s => s.Id).Last();
            //Console.WriteLine(q88);


            //var q888 = db.Students.Where(s => s.DeptId == 10).OrderBy(s => s.Id).LastOrDefault();
            //Console.WriteLine(q888);





            ///// 9.Find Student with Age equal 25. Hint: (using Single and SingleOrDefault)

            // var q9 = db.Students.Single(s => s.Age == 25);
            //  Console.WriteLine(q9);


            //var q99 = db.Students.SingleOrDefault(s => s.Age == 25);
            //  Console.WriteLine(q9);





            ////// 10.	Find Student with DepartmentId equal 8.  Hint: (using Single and SingleOrDefault)

            //var q10 = db.Students.Single(s => s.DeptId == 8);
            //Console.WriteLine(q10);


            //var q100 = db.Students.SingleOrDefault(s => s.DeptId == 8);
            //Console.WriteLine(q100);


            #endregion






        }
    }
}
