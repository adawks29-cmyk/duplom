using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NIRManagementSystem.Models.Entities
{
    public class ResearchWorks
    {
        public int NIR_ID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Cipher { get; set; }
        public int SupervisorID { get; set; }
        public int DepartmentID { get; set; }
        public int StatusID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime PlannedEndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }

        public string? Description { get; set; }     // ← должен быть ТОЛЬКО ОДИН раз!

        // === НОВЫЕ ПОЛЯ ===
        public string? ArticleLink { get; set; }
        public string? WorkType { get; set; }

        // Навигационные свойства
        public virtual Teacher? Supervisor { get; set; }
        public virtual Department? Department { get; set; }
        public virtual NIRStatus? Status { get; set; }
        public virtual ICollection<NIRAuthor> Authors { get; set; } = new List<NIRAuthor>();
        public virtual ICollection<NIRParticipant> Participants { get; set; } = new List<NIRParticipant>();
        public virtual ICollection<NIRStage> Stages { get; set; } = new List<NIRStage>();
    }
}