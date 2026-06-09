using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;

namespace NIRManagementSystem
{
    public partial class Report1Form : Form
    {
        private readonly string _connectionString;
        private readonly Teacher _supervisor;
        private ResearchWorks _selectedWork;
        private List<NIRParticipant> _selectedParticipants = new List<NIRParticipant>();

        // Вспомогательный класс для ComboBox
        private class ResearchWorkItem
        {
            public int NIR_ID { get; set; }
            public string Title { get; set; }

            public override string ToString() => Title;
        }

        public Report1Form(string connectionString, Teacher supervisor)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _supervisor = supervisor;
        }

        private void Report1Form_Load(object sender, EventArgs e)
        {
            LoadResearchWorks();

            // Инициализируем колонки таблицы
            if (dgvParticipants.Columns.Count == 0)
            {
                dgvParticipants.Columns.Add("RowNumber", "№ п/п");
                dgvParticipants.Columns.Add("Author", "Автор (Фамилия И.О.)");
                dgvParticipants.Columns.Add("Position", "Должность");
                dgvParticipants.Columns.Add("Department", "Структурное подразделение");
                dgvParticipants.Columns.Add("Coefficient", "Коэффициент (0,1-1)");
                dgvParticipants.Columns.Add("Signature", "Подпись");
            }
        }

        private void LoadResearchWorks()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Проверяем роль пользователя
                var teacher = context.Teachers
                    .Include(t => t.Role)
                    .FirstOrDefault(t => t.TeacherID == _supervisor.TeacherID);

                List<ResearchWorkItem> works = new List<ResearchWorkItem>();

                if (teacher?.Role?.RoleName == "Главный по НИР" || teacher?.Role?.RoleName == "Supervisor")
                {
                    // СУПЕРВИЗОР - видит ВСЕ работы
                    works = context.ResearchWorks
                        .Select(w => new ResearchWorkItem { NIR_ID = w.NIR_ID, Title = w.Title })
                        .OrderBy(w => w.Title)
                        .ToList();
                }
                else
                {
                    // ПРОСТОЙ ПРЕПОДАВАТЕЛЬ - видит только свои работы
                    works = context.ResearchWorks
                        .Where(w => w.SupervisorID == _supervisor.TeacherID)
                        .Select(w => new ResearchWorkItem { NIR_ID = w.NIR_ID, Title = w.Title })
                        .OrderBy(w => w.Title)
                        .ToList();
                }

                cmbResearchWorks.DataSource = works;
                cmbResearchWorks.DisplayMember = "Title";
                cmbResearchWorks.ValueMember = "NIR_ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки НИР:\n{ex.Message}\n\nInner:\n{ex.InnerException?.Message}",
                    "Ошибка");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                string searchText = txtSearch.Text.ToLower();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    LoadResearchWorks();
                    return;
                }

                // Проверяем роль пользователя
                var teacher = context.Teachers
                    .Include(t => t.Role)
                    .FirstOrDefault(t => t.TeacherID == _supervisor.TeacherID);

                List<ResearchWorkItem> works = new List<ResearchWorkItem>();

                if (teacher?.Role?.RoleName == "Главный по НИР" || teacher?.Role?.RoleName == "Supervisor")
                {
                    // СУПЕРВИЗОР - ищет во ВСЕх работах
                    works = context.ResearchWorks
                        .Where(w => w.Title.ToLower().Contains(searchText))
                        .Select(w => new ResearchWorkItem { NIR_ID = w.NIR_ID, Title = w.Title })
                        .OrderBy(w => w.Title)
                        .ToList();
                }
                else
                {
                    // ПРОСТОЙ ПРЕПОДАВАТЕЛЬ - ищет только в своих работах
                    works = context.ResearchWorks
                        .Where(w => w.SupervisorID == _supervisor.TeacherID &&
                            w.Title.ToLower().Contains(searchText))
                        .Select(w => new ResearchWorkItem { NIR_ID = w.NIR_ID, Title = w.Title })
                        .OrderBy(w => w.Title)
                        .ToList();
                }

                cmbResearchWorks.DataSource = works;
                cmbResearchWorks.DisplayMember = "Title";
                cmbResearchWorks.ValueMember = "NIR_ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при поиске:\n{ex.Message}\n\nInner:\n{ex.InnerException?.Message}",
                    "Ошибка");
            }
        }

        private void cmbResearchWorks_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbResearchWorks.SelectedIndex < 0)
                    return;

                if (cmbResearchWorks.SelectedValue == null)
                    return;

                if (!(cmbResearchWorks.SelectedValue is int nirId))
                    return;

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Загружаем выбранную работу
                _selectedWork = context.ResearchWorks
                    .FirstOrDefault(w => w.NIR_ID == nirId);

                if (_selectedWork != null)
                {
                    // Заполняем ссылку на статью
                    txtArticleLink.Text = _selectedWork.ArticleLink ?? "Ссылка не указана";

                    // Загружаем участников
                    LoadParticipants(nirId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при выборе НИР:\n{ex.Message}\n\nInner:\n{ex.InnerException?.Message}",
                    "Ошибка");
            }
        }

        private void LoadParticipants(int nirId)
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Загружаем участников с информацией о студентах
                _selectedParticipants = context.NIRParticipants
                    .Where(p => p.NIR_ID == nirId && p.StudentID.HasValue)
                    .Include(p => p.Student)
                    .ToList();

                // Заполняем DataGridView
                dgvParticipants.Rows.Clear();

                int rowNumber = 1;
                foreach (var participant in _selectedParticipants)
                {
                    if (participant.Student != null)
                    {
                        // Форматируем ФИО: Фамилия И.О.
                        string firstName = participant.Student.FirstName ?? "";
                        string middleName = participant.Student.MiddleName ?? "";

                        string initials = $"{(firstName.Length > 0 ? firstName[0] + "." : "")}" +
                                        $"{(middleName.Length > 0 ? middleName[0] + "." : "")}".Trim();

                        string author = $"{participant.Student.Surname} {initials}".Trim();

                        dgvParticipants.Rows.Add(
                            rowNumber,
                            author,
                            "Студент",
                            participant.Student.GroupNumber,
                            "", // Коэффициент пусто
                            ""  // Подпись пусто
                        );

                        rowNumber++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки участников:\n{ex.Message}\n\nInner:\n{ex.InnerException?.Message}",
                    "Ошибка");
            }
        }

        private void btnCreateReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedWork == null)
                {
                    MessageBox.Show("Выберите научную работу", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEventName.Text))
                {
                    MessageBox.Show("Введите название мероприятия", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_selectedParticipants.Count == 0)
                {
                    MessageBox.Show("Нет участников для включения в отчёт", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Генерируем документ
                var reportGenerator = new DocumentReportGenerator(_connectionString);

                var eventName = txtEventName.Text;
                var articleLink = txtArticleLink.Text;

                reportGenerator.GenerateReport1(
                    _selectedWork,
                    eventName,
                    articleLink,
                    _selectedParticipants,
                    dgvParticipants
                );

                MessageBox.Show("Служебная записка успешно создана и сохранена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при создании отчёта:\n{ex.Message}\n\nInner:\n{ex.InnerException?.Message}",
                    "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}