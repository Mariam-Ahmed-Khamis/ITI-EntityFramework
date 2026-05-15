using Day01.Models;
using Day2EF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Instructor
    {
        public int Ins_Id { get; set; }
        public string Ins_Name { get; set; }
        public string Ins_Degree { get; set; }
        public decimal Salary { get; set; }


        public int? Dept_Id { get; set; }
        public Department Department { get; set; }


        public ICollection<Ins_Course> InstructorCourses { get; set; } = new HashSet<Ins_Course>();


    }
}
