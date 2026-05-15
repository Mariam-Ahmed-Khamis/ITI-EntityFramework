using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day01.Models
{
    public class Student
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [MinLength(3), MaxLength(20)]
        public string Name { get; set; }

       
        [ForeignKey("Department")]
        public int DeptId { get; set; }

        public Department Department { get; set; }

        public int Age { get; set; }

        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"ID: {Id},Name: {Name},  Age: {Age} , Salary: {Salary} , DeptId: {DeptId},Department => {Department}";
        }


    }
}