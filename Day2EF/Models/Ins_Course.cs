using ConsoleApp1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day2EF.Models
{


    public class Ins_Course
    {
        public int Ins_Id { get; set; }
        public string Evaluation { get; set; }

        public Instructor Instructor { get; set; }

        public int Crs_Id { get; set; }
        public Course Course { get; set; }


    }



}
