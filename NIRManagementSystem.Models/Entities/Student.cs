using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIRManagementSystem.Models.Entities
{
    public class Student
    {
        public int StudentID { get; set; }
        public string Surname { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string GroupNumber { get; set; } = string.Empty;
        public int Course { get; set; }
        public int DepartmentID { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int RoleID { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        

        // Навигационные свойства
        public virtual Department? Department { get; set; }
        public virtual Role? Role { get; set; }

        // Вспомогательные свойства
        public string FullName => $"{Surname} {FirstName} {MiddleName}".Trim();
    }
}
