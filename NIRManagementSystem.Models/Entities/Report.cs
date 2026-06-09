using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace NIRManagementSystem.Models.Entities
{
    /// <summary>
    /// Таблица Reports - основная таблица отчетов о научной деятельности преподавателей
    /// </summary>
    public class Report
    {
        public int ReportID { get; set; }

        // Научный руководитель
        public int SupervisorID { get; set; }

        // Информация о мероприятии
        public int EventTypeID { get; set; }
        public int EventLevelID { get; set; }
        public string EventName { get; set; }
        public string EventOrganizer { get; set; }
        public DateTime EventStartDate { get; set; }
        public DateTime? EventEndDate { get; set; }

        // Информация о работе/доклада
        public int? NIR_ID { get; set; }
        public string ResearchTitle { get; set; }
        public int? RewardTypeID { get; set; }

        // Место проведения и ссылка
        public string EventLocation { get; set; }
        public string EventLink { get; set; }

        // Метаинформация
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Навигационные свойства
        public virtual Teacher Supervisor { get; set; }
        public virtual EventType EventType { get; set; }
        public virtual EventLevel EventLevel { get; set; }
        public virtual ResearchWorks ResearchWork { get; set; }
        public virtual RewardType RewardType { get; set; }

        // Коллекция наград
        public virtual ICollection<ReportAward> Awards { get; set; } = new List<ReportAward>();
    }
}