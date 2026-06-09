using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class NIRStage
    {
        public int StageID { get; set; }
        public int NIR_ID { get; set; }
        public string StageName { get; set; } = string.Empty;
        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public int ProgressPercent { get; set; } = 0;
        public int ResponsibleID { get; set; }
        public string ResponsibleType { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Навигационные свойства
        public virtual ResearchWorks? ResearchWork { get; set; }
    }
}
