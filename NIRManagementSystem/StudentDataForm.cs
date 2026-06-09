using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NIRManagementSystem.Data.Context;
using NIRManagementSystem.Models.Entities;
using System;
using System.Windows.Forms;

namespace NIRManagementSystem
{
    public partial class StudentDataForm : Form
    {
        private int _userId;
        private Student _currentStudent;
        private readonly string _connectionString;

        public StudentDataForm(int userId, Student student)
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

            // Загрузка данных при открытии формы
            LoadStudentData();
        }

        
        private void LoadStudentData()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var student = context.Students
                    .Include(s => s.Department)
                    .Include(s => s.Role)
                    .FirstOrDefault(s => s.StudentID == _userId);

                if (student != null)
                {
                    _currentStudent = student;

                    string fullName = $"{student.Surname} {student.FirstName} {student.MiddleName}".Trim();

                    // === БЛОК ИНФОРМАЦИИ (только для чтения) ===
                    lblFullNameValue.Text = fullName;
                    lblGroupValue.Text = student.GroupNumber;
                    lblDepartmentValue.Text = student.Department?.Name ?? "Не указана";
                    lblRoleValue.Text = student.Role?.RoleName ?? "Не указана";

                    // === БЛОК РЕДАКТИРУЕМЫХ ДАННЫХ ===
                    txtPhone.Text = student.Phone ?? string.Empty;
                    txtEmail.Text = student.Email ?? string.Empty;
                    txtLogin.Text = student.Login ?? string.Empty;

                    // Поле пароля оставляем пустым для безопасности
                    txtNewPassword.Text = string.Empty;
                }
                else
                {
                    MessageBox.Show("Студент не найден в БД", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка LoadStudentData:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
                
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Валидация данных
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

                var student = context.Students.FirstOrDefault(s => s.StudentID == _userId);

                if (student == null)
                {
                    MessageBox.Show("Студент не найден", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // === ОБНОВЛЯЕМ ДАННЫЕ ===
                student.Phone = txtPhone.Text;
                student.Email = txtEmail.Text;
                student.Login = txtLogin.Text;

                // Если введён новый пароль - обновляем его
                if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                {
                    // ⚠️ TODO: Добавить хеширование пароля перед сохранением!
                    student.PasswordHash = txtNewPassword.Text;
                }

                // Сохраняем в БД
                context.Students.Update(student);
                context.SaveChanges();

                MessageBox.Show("Данные сохранены успешно!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}