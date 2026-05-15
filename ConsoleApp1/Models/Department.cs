using System.ComponentModel.DataAnnotations;

namespace Day01.Models
{
    public class Department
    {


        [Key] 
        public int DeptId { get; set; }

        [Required]
        [MinLength(2), MaxLength(25)]
        public string Name { get; set; }

        public ICollection<Student> Students { get; set; } = new HashSet<Student>();

        override public string ToString()
        {
            return $"Id: {DeptId}, Name: {Name}";
        }



    }
}
