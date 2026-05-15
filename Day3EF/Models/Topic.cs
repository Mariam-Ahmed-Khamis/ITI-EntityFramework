using System;
using System.Collections.Generic;

namespace Day3EF.Models;

public partial class Topic
{
    public int TopId { get; set; }

    public string TopName { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
