using ConsoleApp1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day01.Models
{
    public class Student
    {
        public int St_Id { get; set; }
        public string St_Fname { get; set; }
        public string St_Lname { get; set; }
        public string St_Address { get; set; }
        public int St_Age { get; set; }

        public int? Dept_Id { get; set; }
        public Department Department { get; set; }

        public int? St_super { get; set; } 
        public Student Supervisor { get; set; }


        public ICollection<Stud_Course> StudentCourses { get; set; } = new HashSet<Stud_Course>();

        public override string ToString()
        {
            return $"StudentID: {St_Id} , Name: {St_Fname} {St_Lname}, Age: {St_Age}, DeptId: {Dept_Id}";
        }



    }
}