using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Faculty { get; set; } = string.Empty;
    }
}