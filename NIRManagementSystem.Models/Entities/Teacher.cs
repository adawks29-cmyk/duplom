using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class Teacher
    {
        public int TeacherID { get; set; }
        public string Surname { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public int DepartmentID { get; set; }
        public int? PositionID { get; set; }
        public int? DegreeID { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ElibraryLink { get; set; }
        public int RoleID { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastLoginDate { get; set; }

        // Навигационные свойства
        public virtual Department? Department { get; set; }
        public virtual Role? Role { get; set; }
        public virtual Position? Position { get; set; }
        public virtual AcademicDegree? Degree { get; set; }

        // Вспомогательные свойства
        public string FullName => $"{Surname} {FirstName} {MiddleName}".Trim();
    }
}
