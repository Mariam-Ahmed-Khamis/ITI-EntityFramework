using ConsoleApp1.Models;
using System.ComponentModel.DataAnnotations;

namespace Day01.Models
{
    public class Department
    {
        public int Dept_Id { get; set; }
        public string Dept_Name { get; set; }
        public string Dept_Desc { get; set; }
        public string Dept_Location { get; set; }


        public int? Dept_Manager { get; set; } 
        public Instructor ? Manager { get; set; }


        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
    }
}
