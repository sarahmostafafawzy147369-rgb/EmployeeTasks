using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeTasks.Models
{
    public class Projects
    {
        [Key]
        public int ProjectID { get; set; }
        public string? ProjectName { get; set; }
        public string ?Status { get; set; }
        public DateTime Deadline { get; set; }
        public ICollection<EmployeeProject> ?employeeProjects { get; set; }
    }
}
