using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;

namespace NIRManagementSystem
{
    public partial class SupervisorMainForm : Form
    {
        private int _userId;
        private Teacher _currentTeacher;
        private readonly string _connectionString;
        private System.Collections.Generic.List<dynamic> _originalData;

        public SupervisorMainForm(int userId, Teacher teacher)
        {
            InitializeComponent();
            _userId = userId;
            _currentTeacher = teacher;

            // Загрузка строки подключения
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Строка подключения не найдена!");

            // Загрузка данных при открытии формы
            LoadTeacherInfo();
            LoadStatistics();
            LoadAllResearchWorks();

        }

        private void SupervisorMainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadStatistics();
                LoadAllResearchWorks();  // По умолчанию загружаем ВСЕ НИР
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загружает информацию о преподавателе-руководителе (ФИО, кафедра, должность)
        /// </summary>
        private void LoadTeacherInfo()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var teacher = context.Teachers
                    .Include(t => t.Department)
                    .Include(t => t.Position)
                    .FirstOrDefault(t => t.TeacherID == _userId);

                if (teacher != null)
                {
                    _currentTeacher = teacher;

                    lblTeacherName.Text = teacher.FullName;
                    lblDepartment.Text = teacher.Department?.Name ?? "Не указана";
                    lblPosition.Text = teacher.Position?.PositionName ?? "Не указана";

                    lblTeacherName.ForeColor = System.Drawing.Color.White;
                    lblDepartment.ForeColor = System.Drawing.Color.White;
                    lblPosition.ForeColor = System.Drawing.Color.White;

                    this.Text = $"Главный по НИР — {teacher.FullName}";
                }
                else
                {
                    MessageBox.Show("Преподаватель не найден в БД", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadTeacherInfo:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загружает ОБЩУЮ статистику по ВСЕ НИР в системе
        /// </summary>
        private void LoadStatistics()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Берём ВСЕ НИР в системе (без фильтров!)
                var allWorks = context.ResearchWorks.ToList();

                int totalNIR = allWorks.Count;
                int inWork = allWorks.Count(w => w.StatusID == 2);        // "В работе"
                int completed = allWorks.Count(w => w.StatusID == 3);     // "Завершена"
                int overdue = allWorks.Count(w =>
                    w.PlannedEndDate < DateTime.Today && w.StatusID != 3); // Просрочено

                lblTotalNIR.Text = $"📚 Всего НИР: {totalNIR}";
                lblInWork.Text = $"⚙️ В работе: {inWork}";
                lblCompleted.Text = $"✅ Завершено: {completed}";
                lblOverdue.Text = $"⚠️ Просрочено: {overdue}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadStatistics:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// ВСЕ работы в системе (независимо от того, автор ли это)
        /// </summary>
        private void LoadAllResearchWorks()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var allWorks = context.ResearchWorks
                    .Include(rw => rw.Department)
                    .Include(rw => rw.Status)
                    .Include(rw => rw.Supervisor)
                    .Select(rw => new
                    {
                        rw.NIR_ID,
                        rw.Title,
                        rw.Cipher,
                        rw.WorkType,
                        Supervisor = (rw.Supervisor.Surname + " " + rw.Supervisor.FirstName + " " + rw.Supervisor.MiddleName).Trim(),
                        Department = rw.Department.ShortName,
                        Status = rw.Status.StatusName,
                        rw.StartDate,
                        rw.PlannedEndDate,
                        rw.ArticleLink
                    })
                    .ToList();

                _originalData = allWorks.Cast<dynamic>().ToList();

                dgvData.DataSource = null;
                dgvData.DataSource = allWorks;

                if (dgvData.Columns.Count > 0)
                {
                    dgvData.Columns["NIR_ID"].DisplayIndex = 0;
                    dgvData.Columns["NIR_ID"].HeaderText = "ID НИР";

                    dgvData.Columns["Title"].DisplayIndex = 1;
                    dgvData.Columns["Title"].HeaderText = "Название";

                    dgvData.Columns["Cipher"].DisplayIndex = 2;
                    dgvData.Columns["Cipher"].HeaderText = "Шифр";

                    dgvData.Columns["WorkType"].DisplayIndex = 3;
                    dgvData.Columns["WorkType"].HeaderText = "Тип работы";

                    dgvData.Columns["Supervisor"].DisplayIndex = 4;
                    dgvData.Columns["Supervisor"].HeaderText = "Руководитель";

                    dgvData.Columns["Department"].DisplayIndex = 5;
                    dgvData.Columns["Department"].HeaderText = "Кафедра";

                    dgvData.Columns["Status"].DisplayIndex = 6;
                    dgvData.Columns["Status"].HeaderText = "Статус";

                    dgvData.Columns["StartDate"].DisplayIndex = 7;
                    dgvData.Columns["StartDate"].HeaderText = "Дата начала";

                    dgvData.Columns["PlannedEndDate"].DisplayIndex = 8;
                    dgvData.Columns["PlannedEndDate"].HeaderText = "Планируемое окончание";

                    dgvData.Columns["ArticleLink"].DisplayIndex = 9;
                    dgvData.Columns["ArticleLink"].HeaderText = "Ссылка на статью";

                    dgvData.AutoResizeColumns();
                }
                txtSearch.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadAllResearchWorks:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// ВСЕ студенты в системе
        /// </summary>
        private void LoadAllStudents()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // ВСЕ студенты БЕЗ ФИЛЬТРОВ
                var allStudents = context.Students
                    .Include(s => s.Department)
                    .Select(s => new
                    {
                        s.StudentID,
                        FullName = $"{s.Surname} {s.FirstName} {s.MiddleName}".Trim(),
                        s.GroupNumber,
                        Course = s.Course,
                        Department = s.Department.Name,
                        s.Email,
                        s.Phone
                    })
                    .OrderBy(s => s.GroupNumber)
                    .ToList();

                dgvData.DataSource = null;
                dgvData.DataSource = allStudents;

                if (dgvData.Columns.Count > 0)
                {
                    dgvData.Columns[0].HeaderText = "ID студента";
                    dgvData.Columns[1].HeaderText = "ФИО";
                    dgvData.Columns[2].HeaderText = "Группа";
                    dgvData.Columns[3].HeaderText = "Курс";
                    dgvData.Columns[4].HeaderText = "Кафедра";
                    dgvData.Columns[5].HeaderText = "Email";
                    dgvData.Columns[6].HeaderText = "Телефон";

                    dgvData.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadAllStudents:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// ВСЕ преподаватели в системе
        /// </summary>
        private void LoadAllTeachers()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // ВСЕ преподаватели БЕЗ ФИЛЬТРОВ
                var allTeachers = context.Teachers
                    .Include(t => t.Department)
                    .Include(t => t.Position)
                    .Include(t => t.Role)
                    .Select(t => new
                    {
                        t.TeacherID,
                        FullName = t.FullName,
                        Department = t.Department.Name,
                        Position = t.Position.PositionName,
                        Role = t.Role.RoleName,
                        t.Email,
                        t.Phone
                    })
                    .OrderBy(t => t.Department)
                    .ToList();

                dgvData.DataSource = null;
                dgvData.DataSource = allTeachers;

                if (dgvData.Columns.Count > 0)
                {
                    dgvData.Columns[0].HeaderText = "ID";
                    dgvData.Columns[1].HeaderText = "ФИО";
                    dgvData.Columns[2].HeaderText = "Кафедра";
                    dgvData.Columns[3].HeaderText = "Должность";
                    dgvData.Columns[4].HeaderText = "Роль";
                    dgvData.Columns[5].HeaderText = "Email";
                    dgvData.Columns[6].HeaderText = "Телефон";

                    dgvData.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadAllTeachers:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// ВСЕ этапы ВСЕХ НИР в системе
        /// </summary>
        private void LoadAllStages()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // ВСЕ этапы БЕЗ ФИЛЬТРОВ
                var allStages = context.NIRStages
                    .Include(st => st.ResearchWork)
                    .Select(st => new
                    {
                        st.StageID,
                        NIRTitle = st.ResearchWork.Title,
                        st.StageName,
                        st.PlannedStartDate,
                        st.PlannedEndDate,
                        st.ActualEndDate,
                        Progress = st.ProgressPercent + "%",
                        ResponsibleType = st.ResponsibleType ?? "Не указано",
                        IsOverdue = st.ActualEndDate == null && st.PlannedEndDate < DateTime.Today ? "⚠️ ПРОСРОЧЕНО" : "✅ В норме"
                    })
                    .OrderBy(s => s.PlannedEndDate)
                    .ToList();

                dgvData.DataSource = null;
                dgvData.DataSource = allStages;

                if (dgvData.Columns.Count > 0)
                {
                    dgvData.Columns[0].HeaderText = "ID этапа";
                    dgvData.Columns[1].HeaderText = "НИР";
                    dgvData.Columns[2].HeaderText = "Название этапа";
                    dgvData.Columns[3].HeaderText = "Плановое начало";
                    dgvData.Columns[4].HeaderText = "Плановое окончание";
                    dgvData.Columns[5].HeaderText = "Реальное окончание";
                    dgvData.Columns[6].HeaderText = "Прогресс";
                    dgvData.Columns[7].HeaderText = "Тип ответственного";
                    dgvData.Columns[8].HeaderText = "Статус";

                    dgvData.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadAllStages:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // === ОБРАБОТЧИКИ КНОПОК ===

        private void btnMyData_Click(object sender, EventArgs e)
        {
            try
            {
                TeacherDataForm teacherForm = new TeacherDataForm(_userId, _currentTeacher);
                teacherForm.ShowDialog();

                // Опционально: обновляем данные после закрытия формы
                LoadTeacherInfo();
                LoadStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMyWorks_Click(object sender, EventArgs e)
        {
            LoadAllTeachers();

        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            LoadAllStudents();

        }

        private void btnSupervisedNIR_Click(object sender, EventArgs e)
        {
            LoadAllResearchWorks();

        }

        private void btnStages_Click(object sender, EventArgs e)
        {
            LoadAllStages();

        }



        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            FilterData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        /// <summary>
        /// Фильтрует данные по поисковому запросу
        /// </summary>
        private void FilterData()
        {
            try
            {
                if (_originalData == null || _originalData.Count == 0)
                    return;

                string searchText = txtSearch.Text.ToLower();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    dgvData.DataSource = _originalData;
                    return;
                }

                // Фильтруем данные
                var filtered = _originalData
                    .Where(item =>
                        (item.Title?.ToString() ?? "").ToLower().Contains(searchText) ||
                        (item.Cipher?.ToString() ?? "").ToLower().Contains(searchText) ||
                        (item.WorkType?.ToString() ?? "").ToLower().Contains(searchText) ||
                        (item.Department?.ToString() ?? "").ToLower().Contains(searchText))
                    .ToList();

                dgvData.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации:\n{ex.Message}", "Ошибка");
            }
        }

        private void dgvData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Получаем ID НИР из первого столбца
                    int nirId = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells[0].Value);

                    // Открываем форму редактирования
                    ResearchWorkEditForm form = new ResearchWorkEditForm(nirId, _connectionString);
                    form.ShowDialog();

                    // После закрытия формы перезагружаем данные
                    LoadAllResearchWorks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии редактирования:\n{ex.Message}", "Ошибка");
                }
            }
        }

        private void btnPlan_Click(object sender, EventArgs e)
        {
            ResearchPlanForm planForm = new ResearchPlanForm(_userId, _currentTeacher, _connectionString);
            planForm.ShowDialog();
        }

        private void btnCreateNIR_Click(object sender, EventArgs e)
        {
            ResearchWorkCreateForm createForm = new ResearchWorkCreateForm(_userId, _currentTeacher, _connectionString, isTeacher: false);
            createForm.ShowDialog();

            // После закрытия формы обновляем данные
            LoadAllResearchWorks();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                ReportsForm reportsForm = new ReportsForm(_connectionString, _currentTeacher);
                reportsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы отчётов:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
