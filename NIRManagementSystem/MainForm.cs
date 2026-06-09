using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace NIRManagementSystem
{
    public partial class MainForm : Form
    {
        public int CurrentUserId { get; private set; }
        public string CurrentUserType { get; private set; } = string.Empty;
        public Teacher? CurrentTeacher { get; private set; }
        public Student? CurrentStudent { get; private set; }

        // ✅ ИСПРАВЛЕНО: Сделано nullable (string?)
        private readonly string? _connectionString;

        public MainForm()
        {
            InitializeComponent();
        }

        // Основной конструктор
        public MainForm(int userId, string userType, Teacher? teacher = null, Student? student = null) : this()
        {
            CurrentUserId = userId;
            CurrentUserType = userType;
            CurrentTeacher = teacher;
            CurrentStudent = student;

            // Загрузка строки подключения
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Строка подключения не найдена!");

            LoadUserInfo();
            LoadDashboardData();
        }

        private void LoadUserInfo()
        {
            string userName = "Неизвестный пользователь";

            if (CurrentTeacher != null)
                userName = $"{CurrentTeacher.Surname} {CurrentTeacher.FirstName} (Преподаватель)";
            else if (CurrentStudent != null)
                userName = $"{CurrentStudent.Surname} {CurrentStudent.FirstName} (Студент)";

            if (lblCurrentUser != null)
                lblCurrentUser.Text = $"Пользователь: {userName}";

            if (lblWelcome != null)
                lblWelcome.Text = $"Добро пожаловать, {userName.Split(' ')[0]}!";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ConfigureDashboard();
            LoadDashboardData();
        }

        private void ConfigureDashboard()
        {
            if (panelDashboard != null)
                panelDashboard.BackColor = Color.WhiteSmoke;
        }

        private void LoadDashboardData()
        {
            try
            {                
                if (string.IsNullOrEmpty(_connectionString))
                {
                    MessageBox.Show("Строка подключения не инициализирована.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Статистика
                int total = context.ResearchWorks.Count();
                int inWork = context.ResearchWorks.Count(rw => rw.StatusID == 2);     // "В работе"
                int completed = context.ResearchWorks.Count(rw => rw.StatusID == 3); // "Завершена"
                int overdue = context.ResearchWorks.Count(rw =>
                    rw.PlannedEndDate < DateTime.Today && rw.StatusID != 3);

                // Лейблы
                if (lblTotalNIR != null) lblTotalNIR.Text = total.ToString();
                if (lblInWork != null) lblInWork.Text = inWork.ToString();
                if (lblCompleted != null) lblCompleted.Text = completed.ToString();
                if (lblOverdue != null)
                {
                    lblOverdue.Text = overdue.ToString();
                    lblOverdue.ForeColor = overdue > 0 ? Color.Red : Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки статистики:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Заглушки при ошибке
                if (lblTotalNIR != null) lblTotalNIR.Text = "—";
                if (lblInWork != null) lblInWork.Text = "—";
                if (lblCompleted != null) lblCompleted.Text = "—";
                if (lblOverdue != null) lblOverdue.Text = "—";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти из системы?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void allNIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Форма «Все НИР» будет открыта здесь", "В разработке",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void addNewNIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Форма добавления новой НИР будет открыта здесь", "В разработке");
        }

        private void myNIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Форма «Мои НИР» будет открыта здесь", "В разработке");
        }
    }
}