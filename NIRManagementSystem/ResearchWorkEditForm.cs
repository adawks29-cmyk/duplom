using Microsoft.EntityFrameworkCore;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;
using System;
using System.Linq;
using System.Windows.Forms;

namespace NIRManagementSystem
{
    public partial class ResearchWorkEditForm : Form
    {
        private readonly int _nirId;
        private readonly string _connectionString;
        private ResearchWorks? _currentWork;

        public ResearchWorkEditForm(int nirId, string connectionString)
        {
            InitializeComponent();
            _nirId = nirId;
            _connectionString = connectionString;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            this.Load += ResearchWorkEditForm_Load;
        }

        private void ResearchWorkEditForm_Load(object sender, EventArgs e)
        {
            LoadResearchWork();
            LoadStatuses();
        }

        private void LoadResearchWork()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString).Options;

                using var context = new NIRDbContext(options);

                _currentWork = context.ResearchWorks
                    .Include(rw => rw.Status)
                    .Include(rw => rw.Department)
                    .Include(rw => rw.Supervisor)
                    .FirstOrDefault(rw => rw.NIR_ID == _nirId);

                if (_currentWork == null)
                {
                    MessageBox.Show("Работа не найдена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                lblTitle.Text = _currentWork.Title;
                lblDepartment.Text = $"Кафедра: {_currentWork.Department?.Name ?? "—"}";
                lblSupervisor.Text = $"Руководитель: {_currentWork.Supervisor?.FullName ?? "—"}";
                lblStatus.Text = $"Текущий статус: {_currentWork.Status?.StatusName ?? "—"}";

                txtTitle.Text = _currentWork.Title;
                txtCipher.Text = _currentWork.Cipher ?? "";
                txtDescription.Text = _currentWork.Description ?? "";

                dtpStartDate.Value = _currentWork.StartDate;
                dtpPlannedEndDate.Value = _currentWork.PlannedEndDate;
                dtpActualEndDate.Value = _currentWork.ActualEndDate ?? DateTime.Today;
                dtpActualEndDate.Checked = _currentWork.ActualEndDate.HasValue;

                txtArticleLink.Text = _currentWork.ArticleLink ?? "";
                txtWorkType.Text = _currentWork.WorkType ?? "";

                if (_currentWork.StatusID != 0 && cmbStatus.Items.Count > 0)
                    cmbStatus.SelectedValue = _currentWork.StatusID;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatuses()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString).Options;

                using var context = new NIRDbContext(options);

                var statuses = context.NIRStatuses.OrderBy(s => s.StatusID).ToList();

                cmbStatus.DataSource = statuses;
                cmbStatus.DisplayMember = "StatusName";
                cmbStatus.ValueMember = "StatusID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов:\n{ex.Message}", "Ошибка");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Название работы обязательно!", "Валидация");
                    return;
                }

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString).Options;

                using var context = new NIRDbContext(options);

                var work = context.ResearchWorks.FirstOrDefault(rw => rw.NIR_ID == _nirId);
                if (work == null) return;

                work.Title = txtTitle.Text.Trim();
                work.Cipher = txtCipher.Text.Trim();
                work.Description = txtDescription.Text.Trim();
                work.StartDate = dtpStartDate.Value;
                work.PlannedEndDate = dtpPlannedEndDate.Value;
                work.StatusID = (int)cmbStatus.SelectedValue!;
                work.ActualEndDate = dtpActualEndDate.Checked ? dtpActualEndDate.Value : null;
                work.ArticleLink = string.IsNullOrWhiteSpace(txtArticleLink.Text) ? null : txtArticleLink.Text.Trim();
                work.WorkType = string.IsNullOrWhiteSpace(txtWorkType.Text) ? null : txtWorkType.Text.Trim();

                context.SaveChanges();

                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}