using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.SqlServer;
using EmployeeTasks.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTasks.Data
{
    public class MyDbcontext:DbContext
    {
        public DbSet<Users> Users { get; set; } 
        public DbSet<Projects> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProject {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=EmployeeData;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
