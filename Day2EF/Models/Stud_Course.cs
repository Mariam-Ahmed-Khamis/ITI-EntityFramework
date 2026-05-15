using Day01.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{


    public class Stud_Course
    {
        public int St_Id { get; set; }
        public int Grade { get; set; }

        public Student Student { get; set; }

        public int Crs_Id { get; set; }
        public Course Course { get; set; }


    }




}
