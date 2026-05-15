using System;
using System.Collections.Generic;

namespace Day3EF.Models;

public partial class Instructor
{
    public int InsId { get; set; }

    public string InsName { get; set; } = null!;

    public string InsDegree { get; set; } = null!;

    public decimal Salary { get; set; }

    public int? DeptId { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual Department? Dept { get; set; }

    public virtual ICollection<InsCourse> InsCourses { get; set; } = new List<InsCourse>();
}
