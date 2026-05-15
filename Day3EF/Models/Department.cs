using System;
using System.Collections.Generic;

namespace Day3EF.Models;

public partial class Department
{
    public int DeptId { get; set; }

    public string DeptName { get; set; } = null!;

    public string DeptDesc { get; set; } = null!;

    public string DeptLocation { get; set; } = null!;

    public int? DeptManager { get; set; }

    public virtual Instructor? DeptManagerNavigation { get; set; }

    public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
