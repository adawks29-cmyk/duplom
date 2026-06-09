using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class Position
    {
        [Key]
        public int PositionID { get; set; }
        public string PositionName { get; set; } = string.Empty;
    }
}
