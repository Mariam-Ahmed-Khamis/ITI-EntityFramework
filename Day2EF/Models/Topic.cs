using Day01.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Topic
    {
        public int Top_Id { get; set; }
        public string Top_Name { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();

    }
}
