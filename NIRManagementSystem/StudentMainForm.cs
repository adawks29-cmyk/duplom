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
    public partial class StudentMainForm : Form
    {
        private int _userId;
        private Student _currentStudent;
        private readonly string _connectionString;
        private System.Collections.Generic.List<dynamic> _originalData;

        public StudentMainForm(int userId, Student student)
        {
            InitializeComponent();
            _userId = userId;
            _currentStudent = student;

            // Загрузка строки подключения
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Строка подключения не найдена!");

            // Загрузка данных при инициализации
            LoadStudentInfo();
            LoadStatistics();
            LoadMyWorks();
        }

        private void StudentMainForm_Load(object sender, EventArgs e)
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

        private void LoadStudentInfo()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var student = context.Students
                    .Include(s => s.Department)
                    .FirstOrDefault(s => s.StudentID == _userId);

                if (student != null)
                {
                    _currentStudent = student;

                    // Формируем FullName для студента
                    string fullName = $"{student.Surname} {student.FirstName} {student.MiddleName}".Trim();

                    lblStudentName.Text = fullName;
                    lblGroupNumber.Text = $"Группа: {student.GroupNumber}";
                    lblDepartment.Text = $"Кафедра: {student.Department?.Name ?? "Не указана"}";

                    // Белый текст на голубом фоне
                    lblStudentName.ForeColor = System.Drawing.Color.White;
                    lblGroupNumber.ForeColor = System.Drawing.Color.White;
                    lblDepartment.ForeColor = System.Drawing.Color.White;

                    // Обновляем заголовок формы
                    this.Text = $"Личный кабинет студента — {fullName}";
                }
                else
                {
                    MessageBox.Show("Студент не найден в БД", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadStudentInfo:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Получаем все НИР, где студент либо участник, либо автор
                var studentWorks = context.ResearchWorks
                    .Where(rw => context.NIRParticipants
                        .Any(np => np.StudentID == _userId && np.NIR_ID == rw.NIR_ID) ||
                        context.NIRAuthors
                        .Any(na => na.StudentID == _userId && na.NIR_ID == rw.NIR_ID))
                    .ToList();

                // Вычисляем статистику
                int totalNIR = studentWorks.Count;
                int inWork = studentWorks.Count(w => w.StatusID == 2);        // "В работе"
                int completed = studentWorks.Count(w => w.StatusID == 3);     // "Завершена"

                // Обновляем лейблы статистики
                lblTotalNIR.Text = $"📚 Всего НИР: {totalNIR}";
                lblInWork.Text = $"⚙️ В работе: {inWork}";
                lblCompleted.Text = $"✅ Завершено: {completed}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadStatistics:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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
                        .Any(a => a.NIR_ID == rw.NIR_ID && a.StudentID == _userId))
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

        private void btnMyData_Click(object sender, EventArgs e)
        {
            StudentDataForm form = new StudentDataForm(_userId, _currentStudent);
            form.ShowDialog();
        }

        /// <summary>
        /// Обновляет таблицу с работами студента
        /// </summary>
        private void btnMyWorks_Click(object sender, EventArgs e)
        {
            LoadMyWorks();
            MessageBox.Show("Таблица 'Мои работы' обновлена", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}