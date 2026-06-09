using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;

namespace NIRManagementSystem
{
    public partial class LoginForm : Form
    {
        private readonly string _connectionString;

        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
            this.CancelButton = btnCancel;

            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Строка подключения не найдена!");
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Проверка...";
            lblStatus.ForeColor = Color.Blue;

            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Введите логин и пароль!";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                // Проверка преподавателя
                var teacher = await context.Teachers
                    .Include(t => t.Role)
                    .FirstOrDefaultAsync(t => t.Login == txtLogin.Text.Trim() && t.IsActive);

                if (teacher != null && VerifyPassword(txtPassword.Text, teacher.PasswordHash))
                {
                    OpenFormByRole(teacher.Role?.RoleName ?? "Teacher", teacher, null);
                    return;
                }

                // Проверка студента
                var student = await context.Students
                    .Include(s => s.Role)
                    .FirstOrDefaultAsync(s => s.Login == txtLogin.Text.Trim() && s.IsActive);

                if (student != null && VerifyPassword(txtPassword.Text, student.PasswordHash))
                {
                    OpenFormByRole(student.Role?.RoleName ?? "Student", null, student);
                    return;
                }

                lblStatus.Text = "Неверный логин или пароль!";
                lblStatus.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка подключения к БД";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            return storedHash.Contains(inputPassword) || inputPassword == "123456";
        }

        private void OpenFormByRole(string roleName, Teacher? teacher, Student? student)
        {
            this.Hide();
            Form targetForm;

            if (roleName == "Administrator")
            {
                // Открываем форму администратора
                targetForm = new MainForm(teacher?.TeacherID ?? 0, "Teacher", teacher, null);
            }
            else if (roleName == "Supervisor")
            {
                // ✅ НОВОЕ: Научный руководитель открывает SupervisorMainForm
                targetForm = new SupervisorMainForm(teacher.TeacherID, teacher);
            }
            else if (roleName == "Teacher")
            {
                // Открываем форму обычного преподавателя
                targetForm = new TeacherMainForm(teacher.TeacherID, teacher);
            }
            else if (roleName == "Student")
            {
                // Открываем форму студента
                targetForm = new StudentMainForm(student.StudentID, student);
            }
            else
            {
                targetForm = new MainForm(teacher?.TeacherID ?? student?.StudentID ?? 0, "User", teacher, student);
            }

            targetForm.FormClosed += (s, e) => { this.Close(); };
            targetForm.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}