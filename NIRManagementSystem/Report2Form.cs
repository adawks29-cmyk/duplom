using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;

namespace NIRManagementSystem
{
    public partial class Report2Form : Form
    {
        private readonly string _connectionString;
        private readonly Teacher _currentUser;
        private Teacher _selectedTeacher;
        private List<Report> _reports = new List<Report>();
        private List<ReportAward> _reportAwards = new List<ReportAward>();

        private class TeacherItem
        {
            public int TeacherID { get; set; }
            public string FullName { get; set; }
            public override string ToString() => FullName;
        }

        public Report2Form(string connectionString, Teacher currentUser)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _currentUser = currentUser;
        }

        private void Report2Form_Load(object sender, EventArgs e)
        {
            LoadTeachers();
            ConfigureDataGridViews();
        }

        /// <summary>
        /// Конфигурирует DataGridView для редактирования
        /// </summary>
        private void ConfigureDataGridViews()
        {
            // Делаем таблицы редактируемыми
            dgvEvents.AllowUserToAddRows = true;
            dgvEvents.AllowUserToDeleteRows = true;
            dgvEvents.ReadOnly = false;

            dgvAwards.AllowUserToAddRows = true;
            dgvAwards.AllowUserToDeleteRows = true;
            dgvAwards.ReadOnly = false;

            // Добавляем обработчик для удаления пустых строк
            dgvEvents.UserDeletingRow += DgvEvents_UserDeletingRow;
            dgvAwards.UserDeletingRow += DgvAwards_UserDeletingRow;
        }

        private void DgvEvents_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            // Разрешаем удаление
        }

        private void DgvAwards_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            // Разрешаем удаление
        }

        private void LoadTeachers()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var currentTeacher = context.Teachers
                    .Include(t => t.Role)
                    .FirstOrDefault(t => t.TeacherID == _currentUser.TeacherID);

                List<TeacherItem> teachers = new List<TeacherItem>();

                if (currentTeacher?.Role?.RoleName == "Главный по НИР" ||
                    currentTeacher?.Role?.RoleName == "Supervisor")
                {
                    teachers = context.Teachers
                        .Include(t => t.Position)
                        .Include(t => t.Department)
                        .Where(t => t.RoleID != null)
                        .Select(t => new TeacherItem
                        {
                            TeacherID = t.TeacherID,
                            FullName = t.FullName
                        })
                        .OrderBy(t => t.FullName)
                        .ToList();
                }
                else
                {
                    teachers = context.Teachers
                        .Where(t => t.TeacherID == _currentUser.TeacherID)
                        .Select(t => new TeacherItem
                        {
                            TeacherID = t.TeacherID,
                            FullName = t.FullName
                        })
                        .ToList();
                }

                cmbTeacher.DataSource = teachers;
                cmbTeacher.DisplayMember = "FullName";
                cmbTeacher.ValueMember = "TeacherID";

                cmbTeacher.SelectedValue = _currentUser.TeacherID;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки преподавателей:\n{ex.Message}", "Ошибка");
            }
        }

        private void cmbTeacher_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbTeacher.SelectedIndex < 0 || !(cmbTeacher.SelectedValue is int teacherId))
                    return;

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                _selectedTeacher = context.Teachers
                    .Include(t => t.Position)
                    .Include(t => t.Department)
                    .FirstOrDefault(t => t.TeacherID == teacherId);

                if (_selectedTeacher != null)
                {
                    FillTeacherInfo(_selectedTeacher);
                    LoadReports(teacherId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выборе преподавателя:\n{ex.Message}", "Ошибка");
            }
        }

        private void FillTeacherInfo(Teacher teacher)
        {
            try
            {
                lblTeacherFullName.Text = teacher.FullName ?? "";
                lblPosition.Text = teacher.Position?.PositionName ?? "";
                lblDepartment.Text = teacher.Department?.Name ?? "";
                lblInstitute.Text = "Филиал КузГТУ в г. Прокопьевск";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка заполнения информации:\n{ex.Message}", "Ошибка");
            }
        }

        private void LoadReports(int teacherId)
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Загружаем отчёты (мероприятия)
                _reports = context.Reports
                    .Include(r => r.EventType)
                    .Include(r => r.EventLevel)
                    .Where(r => r.SupervisorID == teacherId).ToList();

                // Загружаем награды
                _reportAwards = context.ReportAwards
                    .Include(ra => ra.AwardType)
                    .Where(ra => ra.Report.SupervisorID == teacherId)
                    .ToList();

                FillEventTable();
                FillAwardsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчётов:\n{ex.Message}", "Ошибка");
            }
        }

        private void FillEventTable()
        {
            try
            {
                dgvEvents.Rows.Clear();

                foreach (var report in _reports)
                {
                    dgvEvents.Rows.Add(
                        report.EventType?.EventTypeName ?? "",
                        report.EventLevel?.LevelName ?? "",
                        report.EventOrganizer ?? "",
                        report.EventName ?? "",
                        report.EventStartDate.ToString("dd.MM.yyyy") ?? "",
                        report.EventLocation ?? "",
                        report.EventLink ?? ""
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка заполнения таблицы мероприятий:\n{ex.Message}", "Ошибка");
            }
        }

        private void FillAwardsTable()
        {
            try
            {
                dgvAwards.Rows.Clear();

                foreach (var award in _reportAwards)
                {
                    dgvAwards.Rows.Add(
                        award.AwardName ?? "",
                        award.AwardRecipient ?? "",
                        "Филиал КузГТУ в г. Прокопьевск"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка заполнения таблицы награждений:\n{ex.Message}", "Ошибка");
            }
        }

        private void txtSearchTeacher_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                string searchText = txtSearchTeacher.Text.ToLower();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    LoadTeachers();
                    return;
                }

                var currentTeacher = context.Teachers
                    .Include(t => t.Role)
                    .FirstOrDefault(t => t.TeacherID == _currentUser.TeacherID);

                List<TeacherItem> teachers = new List<TeacherItem>();

                if (currentTeacher?.Role?.RoleName == "Главный по НИР" ||
                    currentTeacher?.Role?.RoleName == "Supervisor")
                {
                    teachers = context.Teachers
                        .Where(t => t.RoleID != null &&
                                    t.FullName.ToLower().Contains(searchText))
                        .Select(t => new TeacherItem
                        {
                            TeacherID = t.TeacherID,
                            FullName = t.FullName
                        })
                        .OrderBy(t => t.FullName)
                        .ToList();
                }
                else
                {
                    teachers = context.Teachers
                        .Where(t => t.TeacherID == _currentUser.TeacherID &&
                                    t.FullName.ToLower().Contains(searchText))
                        .Select(t => new TeacherItem
                        {
                            TeacherID = t.TeacherID,
                            FullName = t.FullName
                        })
                        .ToList();
                }

                cmbTeacher.DataSource = teachers;
                cmbTeacher.DisplayMember = "FullName";
                cmbTeacher.ValueMember = "TeacherID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска:\n{ex.Message}", "Ошибка");
            }
        }

        private void btnCreateReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedTeacher == null)
                {
                    MessageBox.Show("Выберите преподавателя", "Предупреждение");
                    return;
                }

                var reportGenerator = new DocumentReportGenerator(_connectionString);
                reportGenerator.GenerateReport2(
                    _selectedTeacher,
                    _reports,
                    _reportAwards,
                    dgvEvents,
                    dgvAwards
                );

                MessageBox.Show("Анкета успешно создана и сохранена!", "Успех");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании анкеты:\n{ex.Message}\n\nInner: {ex.InnerException?.Message}", "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}