using Day3EF.Context;
using Day3EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
namespace Day03
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
             
           //Iti2Context db = new Iti2Context();


            // Insert Student

            //Student newStudent = new Student
            //{
            //    StFname = "Mariam",
            //    StLname = "Ahmed",
            //    StAddress = "Fayoum",
            //    StAge = 22,
            //    DeptId = 1
            //};

            //db.Students.Add(newStudent);
            //db.SaveChanges();



            // Select

            // Select All Students with Department

            //var students = db.Students
            //                 .Include(s => s.Dept)
            //                 .ToList();

            //Console.WriteLine("All Students:");
            //foreach (var s in students)
            //{
            //    Console.WriteLine($"{s.StId} | {s.StFname} {s.StLname} | Dept: {s.Dept?.DeptName}");
            //}



            // Select One Student

            //var oneStudent = db.Students.Find(5);
            //if (oneStudent != null)
            //    Console.WriteLine($"Found Student: {oneStudent.StFname}");



            // Update

            //var studentToUpdate = db.Students.Find(5);

            //if (studentToUpdate != null)
            //{
            //    studentToUpdate.StFname = " Marioma Updated";
            //    studentToUpdate.StAddress = "Cairo";
            //    db.SaveChanges();
            //    Console.WriteLine("Student Updated Successfully");
            //}


            // Delete

            //var studentToDelete = db.Students.Find(5);
            //if (studentToDelete != null)
            //{
            //    db.Students.Remove(studentToDelete);
            //    db.SaveChanges();
            //    Console.WriteLine("Student Deleted Successfully");
            //}



        }
    }
}