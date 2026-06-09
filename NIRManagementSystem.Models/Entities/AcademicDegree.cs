using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class AcademicDegree
    {
        [Key]
        public int DegreeID { get; set; }
        public string DegreeName { get; set; } = string.Empty;
    }
}
