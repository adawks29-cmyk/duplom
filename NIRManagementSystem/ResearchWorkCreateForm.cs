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

namespace NIRManagementSystem
{
    public partial class ResearchWorkCreateForm : Form
    {
        private int _userId;
        private Teacher _currentTeacher;
        private readonly string _connectionString;
        private bool _isTeacher; // true = TeacherMainForm, false = SupervisorMainForm
                                 private List<ParticipantData> _selectedParticipants = new List<ParticipantData>();
        public ResearchWorkCreateForm(int userId, Teacher teacher, string connectionString, bool isTeacher)
        {
            InitializeComponent();
            _userId = userId;
            _currentTeacher = teacher;
            _connectionString = connectionString;
            _isTeacher = isTeacher;

            LoadDropdownData();
            InitializeParticipantsGrid();
            UpdateAuthorComboBox();
            SetFormInfo();
        }

        /// <summary>
        /// Устанавливает информацию о форме (заголовок, руководитель и т.д.)
        /// </summary>
        private void SetFormInfo()
        {
            lblFormTitle.Text = "Создание новой работы (НИР)";
            lblSubtitle.Text = $"Руководитель: {_currentTeacher.FullName}";
            this.Text = "Создание НИР";
        }

        /// <summary>
        /// Инициализирует таблицу участников (добавляет столбцы)
        /// </summary>
        private void InitializeParticipantsGrid()
        {
            dgvParticipants.Columns.Clear();

            // Скрытый столбец с ID участника
            DataGridViewTextBoxColumn colParticipantId = new DataGridViewTextBoxColumn
            {
                Name = "ParticipantID",
                HeaderText = "ID",
                Visible = false
            };
            dgvParticipants.Columns.Add(colParticipantId);

            // Столбец с полным именем
            DataGridViewTextBoxColumn colFullName = new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Имя",
                Width = 250,
                ReadOnly = true
            };
            dgvParticipants.Columns.Add(colFullName);

            // Столбец с типом (Студент/Преподаватель)
            DataGridViewTextBoxColumn colType = new DataGridViewTextBoxColumn
            {
                Name = "Type",
                HeaderText = "Тип",
                Width = 120,
                ReadOnly = true
            };
            dgvParticipants.Columns.Add(colType);

            // Столбец с ролью в проекте
            DataGridViewTextBoxColumn colRole = new DataGridViewTextBoxColumn
            {
                Name = "RoleInProject",
                HeaderText = "Роль в проекте",
                Width = 200,
                ReadOnly = true
            };
            dgvParticipants.Columns.Add(colRole);

            dgvParticipants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        /// <summary>
        /// Загружает данные для комбобоксов (статусы, кафедры, типы работ)
        /// </summary>
        private void LoadDropdownData()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Загружаем типы работ
                cmbWorkType.Items.Clear();
                cmbWorkType.Items.Add("Статья");
                cmbWorkType.Items.Add("Научный доклад");
                cmbWorkType.Items.Add("Выступление на конференции");
                cmbWorkType.SelectedIndex = 0;

                // Загружаем кафедры
                var departments = context.Departments
                    .Select(d => new { d.DepartmentID, d.Name })
                    .OrderBy(d => d.Name)
                    .ToList();

                cmbDepartment.DataSource = departments;
                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "DepartmentID";

                // Загружаем статусы НИР
                var statuses = context.NIRStatuses
                    .Select(s => new { s.StatusID, s.StatusName })
                    .OrderBy(s => s.StatusName)
                    .ToList();

                cmbStatus.DataSource = statuses;
                cmbStatus.DisplayMember = "StatusName";
                cmbStatus.ValueMember = "StatusID";

                // По умолчанию выбираем статус "В работе" (обычно ID = 2)
                var defaultStatus = statuses.FirstOrDefault(s => s.StatusID == 2);
                if (defaultStatus != null)
                {
                    cmbStatus.SelectedValue = defaultStatus.StatusID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных:\n{ex.Message}", "Ошибка");
            }
        }

        /// <summary>
        /// Обновляет список авторов в зависимости от выбранного типа (Преподаватель/Студент)
        /// </summary>
        private void UpdateAuthorComboBox()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                cmbSelectAuthor.Items.Clear();

                if (rbTeacherAuthor.Checked)
                {
                    // Загружаем список преподавателей
                    // ВАЖНО: ToList() ПЕРЕД Select() для обработки в памяти!
                    var teachers = context.Teachers
                        .ToList() // ← Загружаем всё в памяти
                        .Select(t => new AuthorOption
                        {
                            ID = t.TeacherID,
                            FullName = $"{t.Surname} {t.FirstName} {t.MiddleName}".Trim(),
                            Type = "Преподаватель"
                        })
                        .OrderBy(t => t.FullName)
                        .ToList();

                    foreach (var teacher in teachers)
                    {
                        cmbSelectAuthor.Items.Add(teacher);
                    }

                    // По умолчанию выбираем текущего пользователя
                    var currentUser = teachers.FirstOrDefault(t => t.ID == _userId);
                    if (currentUser != null)
                    {
                        cmbSelectAuthor.SelectedItem = currentUser;
                    }
                    else if (cmbSelectAuthor.Items.Count > 0)
                    {
                        cmbSelectAuthor.SelectedIndex = 0;
                    }
                }
                else if (rbStudentAuthor.Checked)
                {
                    // Загружаем список студентов
                    // ВАЖНО: ToList() ПЕРЕД Select() для обработки в памяти!
                    var students = context.Students
                        .ToList() // ← Загружаем всё в памяти
                        .Select(s => new AuthorOption
                        {
                            ID = s.StudentID,
                            FullName = $"{s.Surname} {s.FirstName} {s.MiddleName}".Trim(),
                            Type = "Студент"
                        })
                        .OrderBy(s => s.FullName)
                        .ToList();

                    foreach (var student in students)
                    {
                        cmbSelectAuthor.Items.Add(student);
                    }

                    if (cmbSelectAuthor.Items.Count > 0)
                    {
                        cmbSelectAuthor.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке авторов:\n{ex.Message}", "Ошибка");
            }
        }


        private void lblArticleLink_Click(object sender, EventArgs e)
        {

        }

        private void rbTeacherAuthor_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTeacherAuthor.Checked)
            {
                UpdateAuthorComboBox();
            }
        }

        private void rbStudentAuthor_CheckedChanged(object sender, EventArgs e)
        {
            if (rbStudentAuthor.Checked)
            {
                UpdateAuthorComboBox();
            }
        }

        private void btnAddParticipant_Click(object sender, EventArgs e)
        {
            // Открываем форму выбора участника
            ParticipantSelectForm participantForm = new ParticipantSelectForm(_connectionString, _selectedParticipants);
            if (participantForm.ShowDialog() == DialogResult.OK)
            {
                var newParticipant = participantForm.SelectedParticipant;
                if (newParticipant != null)
                {
                    _selectedParticipants.Add(newParticipant);
                    RefreshParticipantsGrid();
                }
            }
        }

        private void btnRemoveParticipant_Click(object sender, EventArgs e)
        {
            if (dgvParticipants.SelectedRows.Count > 0)
            {
                int selectedIndex = dgvParticipants.SelectedRows[0].Index;
                if (selectedIndex >= 0 && selectedIndex < _selectedParticipants.Count)
                {
                    _selectedParticipants.RemoveAt(selectedIndex);
                    RefreshParticipantsGrid();
                }
            }
        }

        /// <summary>
        /// Обновляет внешний вид таблицы участников
        /// </summary>
        private void RefreshParticipantsGrid()
        {
            dgvParticipants.Rows.Clear();

            foreach (var participant in _selectedParticipants)
            {
                int rowIndex = dgvParticipants.Rows.Add();
                dgvParticipants.Rows[rowIndex].Cells["ParticipantID"].Value = participant.ID;
                dgvParticipants.Rows[rowIndex].Cells["FullName"].Value = participant.FullName;
                dgvParticipants.Rows[rowIndex].Cells["Type"].Value = participant.Type;
                dgvParticipants.Rows[rowIndex].Cells["RoleInProject"].Value = participant.RoleInProject;
            }
        }

        private void dgvParticipants_SelectionChanged(object sender, EventArgs e)
        {
            btnRemoveParticipant.Enabled = dgvParticipants.SelectedRows.Count > 0;

        }

        /// <summary>
        /// Сохраняет новую НИР в БД
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем заполненность полей
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните название работы!", "Ошибка");
                    return;
                }

                if (cmbDepartment.SelectedValue == null)
                {
                    MessageBox.Show("Пожалуйста, выберите кафедру!", "Ошибка");
                    return;
                }

                if (dtpStartDate.Value >= dtpPlannedEndDate.Value)
                {
                    MessageBox.Show("Дата начала должна быть раньше даты окончания!", "Ошибка");
                    return;
                }

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // ===== 1. СОЗДАЁМ НИР =====
                var newResearchWork = new ResearchWorks
                {
                    Title = txtTitle.Text,
                    Cipher = txtCipher.Text,
                    WorkType = cmbWorkType.SelectedItem?.ToString() ?? "Статья",
                    SupervisorID = _userId, // Текущий пользователь - руководитель
                    DepartmentID = (int)cmbDepartment.SelectedValue,
                    StatusID = (int)cmbStatus.SelectedValue,
                    StartDate = dtpStartDate.Value,
                    PlannedEndDate = dtpPlannedEndDate.Value,
                    ActualEndDate = (cmbStatus.SelectedValue as int? == 3) ? dtpActualEndDate.Value : (DateTime?)null,
                    Description = txtDescription.Text,
                    ArticleLink = txtArticleLink.Text
                };

                context.ResearchWorks.Add(newResearchWork);
                context.SaveChanges();

                int nirID = newResearchWork.NIR_ID;

                // ===== 2. ДОБАВЛЯЕМ АВТОРА =====
                if (cmbSelectAuthor.SelectedItem is AuthorOption selectedAuthor)
                {
                    var authorEntry = new NIRAuthor
                    {
                        NIR_ID = nirID,
                        IsMainAuthor = true,
                        AuthorType = selectedAuthor.Type,
                        DateAdded = DateTime.Now
                    };

                    if (selectedAuthor.Type == "Преподаватель")
                    {
                        authorEntry.TeacherID = selectedAuthor.ID;
                    }
                    else if (selectedAuthor.Type == "Студент")
                    {
                        authorEntry.StudentID = selectedAuthor.ID;
                    }

                    context.NIRAuthors.Add(authorEntry);
                    context.SaveChanges();
                }

                // ===== 3. ДОБАВЛЯЕМ УЧАСТНИКОВ =====
                foreach (var participant in _selectedParticipants)
                {
                    var participantEntry = new NIRParticipant
                    {
                        NIR_ID = nirID,
                        RoleInProject = participant.RoleInProject,
                        DateJoined = DateTime.Now
                    };

                    if (participant.Type == "Студент")
                    {
                        participantEntry.StudentID = participant.ID;
                    }
                    else if (participant.Type == "Преподаватель")
                    {
                        participantEntry.TeacherID = participant.ID;
                    }

                    context.NIRParticipants.Add(participantEntry);
                }

                context.SaveChanges();

                MessageBox.Show("НИР успешно создана!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении НИР:\n{ex.Message}", "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
                
    }

    /// <summary>
    /// Вспомогательный класс для хранения информации об авторе
    /// </summary>
    public class AuthorOption
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Type { get; set; } // "Преподаватель" или "Студент"

        public override string ToString()
        {
            return $"{FullName} ({Type})";
        }
    }

    /// <summary>
    /// Вспомогательный класс для хранения информации об участнике
    /// </summary>
    public class ParticipantData
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string Type { get; set; } // "Студент" или "Преподаватель"
        public string RoleInProject { get; set; } // Роль в проекте
    }
}

