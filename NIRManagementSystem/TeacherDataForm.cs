using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace NIRManagementSystem
{
    public partial class TeacherDataForm : Form
    {
        private int _userId;
        private Teacher _currentTeacher;
        private readonly string _connectionString;

        public TeacherDataForm(int userId, Teacher teacher)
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

            // Подключаем обработчик кнопки редактирования
            btnEditElibrary.Click += btnEditElibrary_Click;

            // Загрузка данных
            LoadTeacherData();
        }

        /// <summary>
        /// Загружает данные преподавателя из БД в форму
        /// </summary>
        private void LoadTeacherData()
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
                    .Include(t => t.Role)
                    .FirstOrDefault(t => t.TeacherID == _userId);

                if (teacher != null)
                {
                    _currentTeacher = teacher;

                    // === БЛОК ИНФОРМАЦИИ (только для чтения) ===
                    lblFullNameValue.Text = teacher.FullName;
                    lblDepartmentValue.Text = teacher.Department?.Name ?? "Не указана";
                    lblPositionValue.Text = teacher.Position?.PositionName ?? "Не указана";
                    lblRoleValue.Text = teacher.Role?.RoleName ?? "Не указана";

                    // === Редактируемые поля ===
                    txtPhone.Text = teacher.Phone ?? string.Empty;
                    txtEmail.Text = teacher.Email ?? string.Empty;
                    txtLogin.Text = teacher.Login ?? string.Empty;
                    txtNewPassword.Text = string.Empty;

                    // === E-LIBRARY ===
                    UpdateElibraryLinkDisplay(teacher.ElibraryLink);
                }
                else
                {
                    MessageBox.Show("Преподаватель не найден в БД", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadTeacherData:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обновляет отображение ссылки e-library
        /// </summary>
        private void UpdateElibraryLinkDisplay(string? link)
        {
            if (string.IsNullOrWhiteSpace(link))
            {
                linkElibraryLink.Text = "(ссылка не указана)";
                linkElibraryLink.Tag = null;
                txtElibraryLink.Text = "";
            }
            else
            {
                linkElibraryLink.Text = "🔗 " + link;
                linkElibraryLink.Tag = link;
                txtElibraryLink.Text = link;
            }

            // По умолчанию показываем LinkLabel
            linkElibraryLink.Visible = true;
            txtElibraryLink.Visible = false;
            btnEditElibrary.Visible = true;
        }

        /// <summary>
        /// Переключает в режим редактирования ссылки e-library
        /// </summary>
        private void btnEditElibrary_Click(object sender, EventArgs e)
        {
            linkElibraryLink.Visible = false;
            txtElibraryLink.Visible = true;
            btnEditElibrary.Visible = false;

            txtElibraryLink.Focus();
            txtElibraryLink.SelectAll();
        }

        /// <summary>
        /// Обработчик клика по ссылке (открытие в браузере)
        /// </summary>
        private void linkElibraryLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                string? url = linkElibraryLink.Tag?.ToString();
                if (!string.IsNullOrEmpty(url))
                {
                    if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                        url = "https://" + url;

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("Ссылка на e-library не указана", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии ссылки:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Сохраняет все изменения
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Email не может быть пустым",
                        "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var teacher = context.Teachers.FirstOrDefault(t => t.TeacherID == _userId);

                if (teacher == null)
                {
                    MessageBox.Show("Преподаватель не найден", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Обновляем данные
                teacher.Phone = txtPhone.Text.Trim();
                teacher.Email = txtEmail.Text.Trim();
                teacher.Login = txtLogin.Text.Trim();
                teacher.ElibraryLink = txtElibraryLink.Text.Trim();   // ← Главное изменение

                if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                {
                    teacher.PasswordHash = txtNewPassword.Text; // TODO: добавить хеширование!
                }

                context.Teachers.Update(teacher);
                context.SaveChanges();

                MessageBox.Show("Данные успешно сохранены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем отображение ссылки
                UpdateElibraryLinkDisplay(teacher.ElibraryLink);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Отмена изменений
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}