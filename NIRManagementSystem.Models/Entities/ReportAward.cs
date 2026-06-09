using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class ReportAward
    {
        public int ReportAwardID { get; set; }
        public int ReportID { get; set; }
        public int AwardTypeID { get; set; }
        public string AwardName { get; set; }
        public string AwardValue { get; set; }  // Например "2000 руб." или "место"
        public string AwardRecipient { get; set; }  // Кто получил награду (ФИО)
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Навигационные свойства
        public virtual Report Report { get; set; }
        public virtual AwardType AwardType { get; set; }
    }
}
