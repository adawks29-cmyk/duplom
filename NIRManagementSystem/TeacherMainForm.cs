using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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

namespace NIRManagementSystem
{
    public partial class TeacherMainForm : Form
    {
        private int _userId;
        private Teacher _currentTeacher;
        private readonly string _connectionString;
        private System.Collections.Generic.List<dynamic> _originalData;


        public TeacherMainForm(int userId, Teacher teacher)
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

            dgvMyWorks.CellDoubleClick += dgvMyWorks_CellDoubleClick;

            // Загрузка данных при открытии формы
            LoadTeacherInfo();
            LoadStatistics();
            LoadMyWorks();
            LoadStudents();
            LoadSupervisedNIR();

        }

        private void TeacherMainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadStatistics();
                LoadMyWorks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загружает информацию о преподавателе (ФИО, кафедра, должность)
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
                    lblTeacherName.Text = teacher.FullName;
                    lblDepartment.Text = teacher.Department?.Name ?? "Не указана";
                    lblPosition.Text = teacher.Position?.PositionName ?? "Не указана";

                    lblTeacherName.ForeColor = System.Drawing.Color.White;
                    lblDepartment.ForeColor = System.Drawing.Color.White;
                    lblPosition.ForeColor = System.Drawing.Color.White;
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
        /// Загружает и выводит статистику по НИР преподавателя
        /// </summary>
        private void LoadStatistics()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Получаем все НИР, где преподаватель является РУКОВОДИТЕЛЕМ
                var supervisedWorks = context.ResearchWorks
                    .Where(rw => rw.SupervisorID == _userId)
                    .ToList();

                // Вычисляем статистику
                int totalNIR = supervisedWorks.Count;
                int inWork = supervisedWorks.Count(w => w.StatusID == 2);        // "В работе"
                int completed = supervisedWorks.Count(w => w.StatusID == 3);     // "Завершена"
                int overdue = supervisedWorks.Count(w =>
                    w.PlannedEndDate < DateTime.Today && w.StatusID != 3);       // Просрочено

                // Обновляем лейблы статистики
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
        /// Загружает таблицу с работами, где преподаватель является АВТОРОМ
        /// </summary>
        /// <summary>
        /// Загружает работы, где преподаватель является АВТОРОМ
        /// </summary>
        private void LoadMyWorks()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var myWorks = context.ResearchWorks
                    .Where(rw => context.NIRAuthors
                        .Any(a => a.NIR_ID == rw.NIR_ID && a.TeacherID == _userId))
                    .Include(rw => rw.Department)
                    .Include(rw => rw.Status)
                    .Select(rw => new
                    {
                        rw.NIR_ID,
                        rw.Title,
                        rw.Cipher,
                        rw.WorkType,
                        Department = rw.Department.Name,
                        Status = rw.Status.StatusName,
                        rw.StartDate,
                        rw.PlannedEndDate,
                        rw.ArticleLink
                    })
                    .ToList();

                _originalData = myWorks.Cast<dynamic>().ToList();

                dgvMyWorks.DataSource = null;
                dgvMyWorks.DataSource = myWorks;

                if (dgvMyWorks.Columns.Count > 0)
                {
                    // Устанавливаем DisplayIndex для правильного порядка
                    dgvMyWorks.Columns["NIR_ID"].DisplayIndex = 0;
                    dgvMyWorks.Columns["NIR_ID"].HeaderText = "ID НИР";

                    dgvMyWorks.Columns["Title"].DisplayIndex = 1;
                    dgvMyWorks.Columns["Title"].HeaderText = "Название работы";

                    dgvMyWorks.Columns["Cipher"].DisplayIndex = 2;
                    dgvMyWorks.Columns["Cipher"].HeaderText = "Шифр";

                    dgvMyWorks.Columns["WorkType"].DisplayIndex = 3;
                    dgvMyWorks.Columns["WorkType"].HeaderText = "Тип работы";

                    dgvMyWorks.Columns["Department"].DisplayIndex = 4;
                    dgvMyWorks.Columns["Department"].HeaderText = "Кафедра";

                    dgvMyWorks.Columns["Status"].DisplayIndex = 5;
                    dgvMyWorks.Columns["Status"].HeaderText = "Статус";

                    dgvMyWorks.Columns["StartDate"].DisplayIndex = 6;
                    dgvMyWorks.Columns["StartDate"].HeaderText = "Дата начала";

                    dgvMyWorks.Columns["PlannedEndDate"].DisplayIndex = 7;
                    dgvMyWorks.Columns["PlannedEndDate"].HeaderText = "Планируемое окончание";

                    dgvMyWorks.Columns["ArticleLink"].DisplayIndex = 8;
                    dgvMyWorks.Columns["ArticleLink"].HeaderText = "Ссылка на статью";

                    dgvMyWorks.AutoResizeColumns();
                }

                txtSearch.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadMyWorks:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загружает студентов под руководством этого преподавателя
        /// </summary>
        private void LoadStudents()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Получаем студентов, которые участвуют в НИР под нашим руководством
                var students = context.Students
                    .Where(s => context.NIRParticipants
                        .Any(np => np.StudentID == s.StudentID &&
                            context.ResearchWorks.Any(rw =>
                                rw.NIR_ID == np.NIR_ID && rw.SupervisorID == _userId)))
                    .Include(s => s.Department)
                    .Distinct()
                    .Select(s => new
                    {
                        s.StudentID,
                        FullName = $"{s.Surname} {s.FirstName} {s.MiddleName}".Trim(),
                        s.GroupNumber,
                        Department = s.Department.Name,
                        s.Email
                    })
                    .ToList();

                // Очищаем и заполняем DataGridView
                dgvMyWorks.DataSource = null;
                dgvMyWorks.DataSource = students;

                // Настраиваем столбцы
                if (dgvMyWorks.Columns.Count > 0)
                {
                    dgvMyWorks.Columns[0].HeaderText = "ID студента";
                    dgvMyWorks.Columns[1].HeaderText = "ФИО";
                    dgvMyWorks.Columns[2].HeaderText = "Группа";
                    dgvMyWorks.Columns[3].HeaderText = "Кафедра";
                    dgvMyWorks.Columns[4].HeaderText = "Email";

                    dgvMyWorks.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadStudents:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загружает НИР, которыми этот преподаватель руководит
        /// </summary>
        private void LoadSupervisedNIR()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var supervisedWorks = context.ResearchWorks
                    .Where(rw => rw.SupervisorID == _userId)
                    .Include(rw => rw.Department)
                    .Include(rw => rw.Status)
                    .Select(rw => new
                    {
                        rw.NIR_ID,
                        rw.Title,
                        rw.Cipher,
                        rw.WorkType,
                        Department = rw.Department.Name,
                        Status = rw.Status.StatusName,
                        rw.StartDate,
                        rw.PlannedEndDate,
                        rw.ArticleLink
                    })
                    .ToList();

                dgvMyWorks.DataSource = null;
                dgvMyWorks.DataSource = supervisedWorks;

                if (dgvMyWorks.Columns.Count > 0)
                {
                    dgvMyWorks.Columns["NIR_ID"].DisplayIndex = 0;
                    dgvMyWorks.Columns["NIR_ID"].HeaderText = "ID НИР";

                    dgvMyWorks.Columns["Title"].DisplayIndex = 1;
                    dgvMyWorks.Columns["Title"].HeaderText = "Название работы";

                    dgvMyWorks.Columns["Cipher"].DisplayIndex = 2;
                    dgvMyWorks.Columns["Cipher"].HeaderText = "Шифр";

                    dgvMyWorks.Columns["WorkType"].DisplayIndex = 3;
                    dgvMyWorks.Columns["WorkType"].HeaderText = "Тип работы";

                    dgvMyWorks.Columns["Department"].DisplayIndex = 4;
                    dgvMyWorks.Columns["Department"].HeaderText = "Кафедра";

                    dgvMyWorks.Columns["Status"].DisplayIndex = 5;
                    dgvMyWorks.Columns["Status"].HeaderText = "Статус";

                    dgvMyWorks.Columns["StartDate"].DisplayIndex = 6;
                    dgvMyWorks.Columns["StartDate"].HeaderText = "Дата начала";

                    dgvMyWorks.Columns["PlannedEndDate"].DisplayIndex = 7;
                    dgvMyWorks.Columns["PlannedEndDate"].HeaderText = "Планируемое окончание";

                    dgvMyWorks.Columns["ArticleLink"].DisplayIndex = 8;
                    dgvMyWorks.Columns["ArticleLink"].HeaderText = "Ссылка на статью";

                    dgvMyWorks.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadSupervisedNIR:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загружает этапы всех руководимых НИР
        /// </summary>
        private void LoadStages()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Получаем все этапы НИР, где преподаватель руководитель
                var stages = context.NIRStages
                    .Where(st => context.ResearchWorks
                        .Any(rw => rw.NIR_ID == st.NIR_ID && rw.SupervisorID == _userId))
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
                        IsOverdue = st.ActualEndDate == null && st.PlannedEndDate < DateTime.Today ? "⚠️ ПРОСРОЧЕНО" : "В норме"
                    })
                    .OrderBy(s => s.PlannedEndDate)
                    .ToList();

                // Очищаем и заполняем DataGridView
                dgvMyWorks.DataSource = null;
                dgvMyWorks.DataSource = stages;

                // Настраиваем столбцы
                if (dgvMyWorks.Columns.Count > 0)
                {
                    dgvMyWorks.Columns[0].HeaderText = "ID этапа";
                    dgvMyWorks.Columns[1].HeaderText = "НИР";
                    dgvMyWorks.Columns[2].HeaderText = "Название этапа";
                    dgvMyWorks.Columns[3].HeaderText = "Плановое начало";
                    dgvMyWorks.Columns[4].HeaderText = "Плановое окончание";
                    dgvMyWorks.Columns[5].HeaderText = "Реальное окончание";
                    dgvMyWorks.Columns[6].HeaderText = "Прогресс";
                    dgvMyWorks.Columns[7].HeaderText = "Тип ответственного";
                    dgvMyWorks.Columns[8].HeaderText = "Статус";

                    dgvMyWorks.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadStages:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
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
            LoadMyWorks();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnUploadWork_Click(object sender, EventArgs e)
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

        private void btnSupervisedNIR_Click(object sender, EventArgs e)
        {
            LoadSupervisedNIR();
        }

        private void btnStages_Click(object sender, EventArgs e)
        {
            LoadStages();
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

        private void FilterData()
        {
            try
            {
                if (_originalData == null || _originalData.Count == 0)
                    return;

                string searchText = txtSearch.Text.ToLower();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    dgvMyWorks.DataSource = _originalData;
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

                dgvMyWorks.DataSource = filtered;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации:\n{ex.Message}", "Ошибка");
            }
        }

        private void dgvMyWorks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Получаем ID НИР из первого столбца
                    int nirId = Convert.ToInt32(dgvMyWorks.Rows[e.RowIndex].Cells[0].Value);

                    // Открываем форму редактирования
                    ResearchWorkEditForm form = new ResearchWorkEditForm(nirId, _connectionString);
                    form.ShowDialog();

                    // После закрытия формы перезагружаем данные
                    LoadMyWorks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии редактирования:\n{ex.Message}", "Ошибка");
                }
            }
        }

        private void btnCreateNIR_Click(object sender, EventArgs e)
        {
            ResearchWorkCreateForm createForm = new ResearchWorkCreateForm(_userId, _currentTeacher, _connectionString, isTeacher: true);
            createForm.ShowDialog();

            // После закрытия формы обновляем данные
            LoadMyWorks();
        }
    }
}
