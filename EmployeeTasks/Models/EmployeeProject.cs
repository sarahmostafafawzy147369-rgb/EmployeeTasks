using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeTasks.Models
{
    public class EmployeeProject
    {
        [Key]
        public int EmployeeProjectID { get; set; }
        public int EmployeeID { get; set; }
        [ForeignKey ("EmployeeID")]
        public Users Users { get; set; }
        public int ProjectID { get; set; }
        [ForeignKey("ProjectID")]
        public Projects  Projects { get; set; }
        public string? RoleInProject { get; set; }
        public string? Status { get; set; }
        public DateTime AssignedDate = DateTime.Now.AddHours(2);
        public decimal Salary { get; set; }
    }
}
