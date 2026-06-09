using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class NIRParticipant
    {
        public int ParticipantID { get; set; }
        public int NIR_ID { get; set; }
        public int? StudentID { get; set; }
        public int? TeacherID { get; set; }
        public string? RoleInProject { get; set; }
        public DateTime DateJoined { get; set; } = DateTime.Now;

        // Навигационные свойства
        public virtual ResearchWorks? ResearchWork { get; set; }
        public virtual Student? Student { get; set; }
        public virtual Teacher? Teacher { get; set; }
    }
}
