using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NIRManagementSystem.BLL.Services
{
    public class TeacherService
    {
        private readonly string _connectionString;

        public TeacherService(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentException("Строка подключения не может быть пустой");
            _connectionString = connectionString;
        }

        // Получить полную информацию о преподавателе
        public async Task<Teacher> GetTeacherWithDetailsAsync(int teacherID)
        {
            var options = new DbContextOptionsBuilder<NIRDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new NIRDbContext(options);

            return await context.Teachers
                .Include(t => t.Department)
                .Include(t => t.Position)
                .Include(t => t.Degree)
                .Include(t => t.Role)
                .FirstOrDefaultAsync(t => t.TeacherID == teacherID);
        }

        // Получить все НИР, где преподаватель руководитель
        public async Task<List<ResearchWorks>> GetSupervisedNIRAsync(int teacherID)
        {
            var options = new DbContextOptionsBuilder<NIRDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new NIRDbContext(options);

            return await context.ResearchWorks
                .Where(rw => rw.SupervisorID == teacherID)
                .Include(rw => rw.Status)
                .Include(rw => rw.Department)
                .ToListAsync();
        }

        // Получить статистику
        public async Task<(int total, int inWork, int completed, int overdue)> GetNIRStatisticsAsync(int teacherID)
        {
            var options = new DbContextOptionsBuilder<NIRDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new NIRDbContext(options);

            var works = await context.ResearchWorks
                .Where(rw => rw.SupervisorID == teacherID)
                .ToListAsync();

            int total = works.Count;
            int inWork = works.Count(w => w.StatusID == 2);
            int completed = works.Count(w => w.StatusID == 3);
            int overdue = works.Count(w => w.PlannedEndDate < DateTime.Today && w.StatusID != 3);

            return (total, inWork, completed, overdue);
        }

        // Получить студентов под руководством
        public async Task<List<Student>> GetStudentsUnderSupervisionAsync(int teacherID)
        {
            var options = new DbContextOptionsBuilder<NIRDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new NIRDbContext(options);

            return await context.Students
                .Where(s => context.NIRParticipants
                    .Any(p => p.StudentID == s.StudentID &&
                        context.ResearchWorks.Any(rw => rw.NIR_ID == p.NIR_ID && rw.SupervisorID == teacherID)))
                .Include(s => s.Department)
                .Distinct()
                .ToListAsync();
        }

        // Получить этапы для руководимых работ
        public async Task<List<NIRStage>> GetStagesForSupervisedNIRAsync(int teacherID)
        {
            var options = new DbContextOptionsBuilder<NIRDbContext>()
                .UseSqlServer(_connectionString)
                .Options;

            using var context = new NIRDbContext(options);

            return await context.NIRStages
                .Where(st => context.ResearchWorks
                    .Any(rw => rw.NIR_ID == st.NIR_ID && rw.SupervisorID == teacherID))
                .ToListAsync();
        }
    }
}