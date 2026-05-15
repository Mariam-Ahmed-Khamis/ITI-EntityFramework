using ConsoleApp1.Models;
using Day01.Models;
using SelfRelation.Context;

namespace Day2EF
{
    internal class Program
    {
        static void Main(string[] args)
        {



            AppDbContext db = new AppDbContext();

           
            ////////// Department
            
            
            //// add

            //var dept1 = new Department { Dept_Name = ".Net", Dept_Desc = "Full Stack", Dept_Location = "Fayoum" };
            //var dept2 = new Department { Dept_Name = "AI", Dept_Desc = "Machine Learning", Dept_Location = "Smart" };
            //db.AddRange(dept1, dept2);
            //db.SaveChanges();



            //// Update

            //var dept = db.Departments.FirstOrDefault(d => d.Dept_Name == ".Net");

            //if (dept != null)
            //{
            //    dept.Dept_Location = "Smart";
            //    db.SaveChanges();
            //}


            ////  Delete

            //var DeleteDept = db.Departments.FirstOrDefault(s => s.Dept_Name == "AI");

            //if (DeleteDept != null)
            //{
            //    db.Remove(DeleteDept);
            //    db.SaveChanges();
            //}




            ////// Student

            //// add

            // var std1 = new Student{ St_Fname = "Mariam", St_Lname = "Ahmed",St_Age = 22,St_Address = "Fayoum",Dept_Id = 1 };
            // var std2 = new Student { St_Fname = "Youssef", St_Lname = "Ahmed", St_Age = 25, St_Address = "Fayoum", Dept_Id = 1 };

            //db.AddRange(std1,std2);
            //db.SaveChanges();


            //// display

            //var ShowStudents = db.Students.Where(s => s.St_Age > 20);
            //foreach (var s in ShowStudents)
            //{
            //    Console.WriteLine(s);
            //}


            //// Delete

            //var DeleteStudent = db.Students.FirstOrDefault(s => s.St_Fname == "Youssef");
            //if (DeleteStudent != null)
            //{
            //    db.Students.Remove(DeleteStudent);
            //    db.SaveChanges();
            //}



            ////// Instructor

            //// add

            //var ins = new Instructor
            //{
            //    Ins_Name = "Dr Mohamed",
            //    Ins_Degree = "PhD",
            //    Salary = 15000,
            //    Dept_Id = 1
            //};

            //db.Add(ins);
            //db.SaveChanges();


            //// Update 

            //var Updateins = db.Instructors.Where(ins => ins.Salary < 20000);

            //foreach (var ins in Updateins)
            //{ 
            //    ins.Salary += 2000;
            //}

            //db.SaveChanges();







        }
    }
}
