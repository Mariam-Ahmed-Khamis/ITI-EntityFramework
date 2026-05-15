using Microsoft.EntityFrameworkCore;
using SelfRelation.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SelfRelation.Context
{
    public class AppDbContext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-LV51JT0\\MOSTAFA;Database=SelfRelation;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Employee> Employees { get; set; }



    }
}
