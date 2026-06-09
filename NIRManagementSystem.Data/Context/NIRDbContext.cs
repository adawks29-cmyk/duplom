using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NIRManagementSystem.Data.Context
{
    public class NIRDbContext : DbContext
    {
        public NIRDbContext(DbContextOptions<NIRDbContext> options) : base(options)
        {
        }

        // DbSet'ы
        public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<AcademicDegree> AcademicDegrees { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<ResearchWorks> ResearchWorks { get; set; }
        public DbSet<NIRParticipant> NIRParticipants { get; set; }
        public DbSet<NIRStage> NIRStages { get; set; }
        public DbSet<NIRAuthor> NIRAuthors { get; set; }
        public DbSet<NIRStatus> NIRStatuses { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportAward> ReportAwards { get; set; }
        public DbSet<AwardType> AwardTypes { get; set; }
        public DbSet<EventLevel> EventLevels { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        public DbSet<RewardType> RewardTypes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === КОНФИГУРАЦИЯ ТАБЛИЦ ===
            modelBuilder.Entity<NIRStatus>().ToTable("NIR_Statuses");
            modelBuilder.Entity<NIRAuthor>().ToTable("NIR_Authors");
            modelBuilder.Entity<NIRParticipant>().ToTable("NIR_Participants");
            modelBuilder.Entity<ResearchWorks>().ToTable("ResearchWorks");
            modelBuilder.Entity<Student>().ToTable("Students");
            // === ОСНОВНЫЕ СУЩНОСТИ ===
            modelBuilder.Entity<ResearchWorks>()
                .HasKey(r => r.NIR_ID);

            modelBuilder.Entity<ResearchWorks>()
                .Property(r => r.NIR_ID)
                .ValueGeneratedOnAdd();

            // === Справочники (явно указываем ключи) ===
            modelBuilder.Entity<AcademicDegree>()
                .HasKey(d => d.DegreeID);

            modelBuilder.Entity<Position>()
                .HasKey(p => p.PositionID);

            modelBuilder.Entity<NIRStatus>()
                .HasKey(s => s.StatusID);

            modelBuilder.Entity<Role>()
                .HasKey(r => r.RoleID);

            modelBuilder.Entity<Department>()
                .HasKey(d => d.DepartmentID);

            // === Связи ===
            modelBuilder.Entity<ResearchWorks>()
                .HasOne(r => r.Supervisor)
                .WithMany()
                .HasForeignKey(r => r.SupervisorID);

            modelBuilder.Entity<ResearchWorks>()
                .HasOne(r => r.Department)
                .WithMany()
                .HasForeignKey(r => r.DepartmentID);

            modelBuilder.Entity<ResearchWorks>()
                .HasOne(r => r.Status)
                .WithMany()
                .HasForeignKey(r => r.StatusID);

            // NIRAuthor
            modelBuilder.Entity<NIRAuthor>()
                .HasKey(a => a.AuthorID);

            modelBuilder.Entity<NIRAuthor>()
                .HasOne(a => a.ResearchWork)
                .WithMany(r => r.Authors)
                .HasForeignKey(a => a.NIR_ID)
                .OnDelete(DeleteBehavior.Cascade);

            // NIRParticipant
            modelBuilder.Entity<NIRParticipant>()
                .HasKey(p => p.ParticipantID);

            modelBuilder.Entity<NIRParticipant>()
                .HasOne(p => p.ResearchWork)
                .WithMany(r => r.Participants)
                .HasForeignKey(p => p.NIR_ID)
                .OnDelete(DeleteBehavior.Cascade);

            // NIRStage
            modelBuilder.Entity<NIRStage>()
                .HasKey(s => s.StageID);

            modelBuilder.Entity<NIRStage>()
                .HasOne(s => s.ResearchWork)
                .WithMany(r => r.Stages)
                .HasForeignKey(s => s.NIR_ID)
                .OnDelete(DeleteBehavior.Cascade);

            // Связь Teachers -> Departments
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Department)
                .WithMany()
                .HasForeignKey(t => t.DepartmentID)
                .OnDelete(DeleteBehavior.NoAction);

            // Связь Teachers -> Positions
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Position)
                .WithMany()
                .HasForeignKey(t => t.PositionID)
                .OnDelete(DeleteBehavior.NoAction);

            // Связь Teachers -> Roles
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Role)
                .WithMany()
                .HasForeignKey(t => t.RoleID)
                .OnDelete(DeleteBehavior.NoAction);

            // Связь Teachers -> AcademicDegrees
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Degree)
                .WithMany()
                .HasForeignKey(t => t.DegreeID)
                .OnDelete(DeleteBehavior.NoAction);

            // === СВЯЗИ ДЛЯ STUDENTS ===
            // Students to Department
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany()
                .HasForeignKey(s => s.DepartmentID)
                .OnDelete(DeleteBehavior.NoAction);

            // Students to Role
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Role)
                .WithMany()
                .HasForeignKey(s => s.RoleID)
                .OnDelete(DeleteBehavior.NoAction);

            // Конфигурация таблицы NIRStatus с правильным именем
            modelBuilder.Entity<NIRStatus>()
                .ToTable("NIR_Statuses");

            // Конфигурация таблицы ResearchWorks
            modelBuilder.Entity<ResearchWorks>()
                .ToTable("ResearchWorks");

            modelBuilder.Entity<ResearchWorks>()
                .Property(r => r.ArticleLink)
                .HasMaxLength(500)
                .IsRequired(false);

            modelBuilder.Entity<ResearchWorks>()
                .Property(r => r.WorkType)
                .HasMaxLength(100)
                .IsRequired(false);

            modelBuilder.Entity<NIRStage>().ToTable("NIR_Stages");

            // === КОНФИГУРАЦИЯ ТАБЛИЦ ОТЧЕТОВ ===
            modelBuilder.Entity<Report>().ToTable("Reports");
            modelBuilder.Entity<ReportAward>().ToTable("ReportAwards");
            modelBuilder.Entity<AwardType>().ToTable("AwardTypes");
            modelBuilder.Entity<EventLevel>().ToTable("EventLevels");
            modelBuilder.Entity<EventType>().ToTable("EventTypes");
            modelBuilder.Entity<RewardType>().ToTable("RewardTypes");

            // === СВЯЗИ ДЛЯ REPORTS ===
            modelBuilder.Entity<Report>()
                .HasOne(r => r.Supervisor)
                .WithMany()
                .HasForeignKey(r => r.SupervisorID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.EventType)
                .WithMany()
                .HasForeignKey(r => r.EventTypeID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.EventLevel)
                .WithMany()
                .HasForeignKey(r => r.EventLevelID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.ResearchWork)
                .WithMany()
                .HasForeignKey(r => r.NIR_ID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.RewardType)
                .WithMany()
                .HasForeignKey(r => r.RewardTypeID)
                .OnDelete(DeleteBehavior.SetNull);

            // === СВЯЗИ ДЛЯ REPORT_AWARDS ===
            modelBuilder.Entity<ReportAward>()
                .HasOne(ra => ra.Report)
                .WithMany(r => r.Awards)
                .HasForeignKey(ra => ra.ReportID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReportAward>()
                .HasOne(ra => ra.AwardType)
                .WithMany()
                .HasForeignKey(ra => ra.AwardTypeID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}