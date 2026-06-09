using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class RewardType
    {
        public int RewardTypeID { get; set; }
        public string RewardTypeName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
