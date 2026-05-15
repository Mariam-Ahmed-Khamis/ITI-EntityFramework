using System;
using System.Collections.Generic;
using System.Text;

namespace SelfRelation.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public int ? ManagerId { get; set; }

        public Employee Manager { get; set; }

        public virtual ICollection <Employee> Employees { get; set; } = new HashSet <Employee>();



    }
}
