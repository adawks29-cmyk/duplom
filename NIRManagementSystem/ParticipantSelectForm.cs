using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Data.Context;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;

namespace NIRManagementSystem
{
    public partial class ParticipantSelectForm : Form
    {
        private readonly string _connectionString;
        private List<ParticipantData> _alreadySelectedParticipants;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ParticipantData? SelectedParticipant { get; private set; }

        /// <summary>
        /// Форма для выбора участника (студента или преподавателя)
        /// </summary>
        public ParticipantSelectForm(string connectionString, List<ParticipantData> alreadySelected)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _alreadySelectedParticipants = alreadySelected ?? new List<ParticipantData>();
            LoadParticipants();
        }

        /// <summary>
        /// Загружает список возможных участников (студентов и преподавателей)
        /// </summary>
        private void LoadParticipants()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var participants = new List<ParticipantData>();

                // Загружаем студентов
                var students = context.Students
                    .Select(s => new ParticipantData
                    {
                        ID = s.StudentID,
                        FullName = $"{s.Surname} {s.FirstName} {s.MiddleName}".Trim(),
                        Type = "Студент",
                        RoleInProject = ""
                    })
                    .ToList();

                // Загружаем преподавателей
                var teachers = context.Teachers
                    .Select(t => new ParticipantData
                    {
                        ID = t.TeacherID,
                        FullName = $"{t.Surname} {t.FirstName} {t.MiddleName}".Trim(),
                        Type = "Преподаватель",
                        RoleInProject = ""
                    })
                    .ToList();

                participants.AddRange(students);
                participants.AddRange(teachers);

                // Фильтруем тех, кто уже выбран
                participants = participants
                    .Where(p => !_alreadySelectedParticipants.Any(sp => sp.ID == p.ID && sp.Type == p.Type))
                    .OrderBy(p => p.FullName)
                    .ToList();

                dgvParticipants.DataSource = participants;

                // Настраиваем столбцы
                if (dgvParticipants.Columns.Count > 0)
                {
                    dgvParticipants.Columns[0].HeaderText = "ID";
                    dgvParticipants.Columns[0].Visible = false;

                    dgvParticipants.Columns[1].HeaderText = "Имя";
                    dgvParticipants.Columns[1].Width = 250;

                    dgvParticipants.Columns[2].HeaderText = "Тип";
                    dgvParticipants.Columns[2].Width = 120;

                    dgvParticipants.Columns[3].HeaderText = "Роль в проекте";
                    dgvParticipants.Columns[3].Width = 200;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке участников:\n{ex.Message}", "Ошибка");
            }
        }

        /// <summary>
        /// Подтверждает выбор участника
        /// </summary>
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvParticipants.SelectedRows.Count > 0)
            {
                var selectedRow = dgvParticipants.SelectedRows[0];

                SelectedParticipant = new ParticipantData
                {
                    ID = (int)selectedRow.Cells[0].Value,
                    FullName = selectedRow.Cells[1].Value.ToString(),
                    Type = selectedRow.Cells[2].Value.ToString(),
                    RoleInProject = txtRole.Text // Вводит пользователь
                };

                if (string.IsNullOrWhiteSpace(SelectedParticipant.RoleInProject))
                {
                    MessageBox.Show("Пожалуйста, укажите роль в проекте!", "Ошибка");
                    return;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите участника!", "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}