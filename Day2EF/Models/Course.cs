using Day2EF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Course
    {
        public int Crs_Id { get; set; }
        public string Crs_Name { get; set; }
        public int Crs_Duration { get; set; }


        public int Top_Id { get; set; }
        public Topic Topic { get; set; }


        public ICollection<Stud_Course> StudentCourses { get; set; } = new HashSet<Stud_Course>();
        public ICollection<Ins_Course> InstructorCourses { get; set; } = new HashSet<Ins_Course>();
    }
}
