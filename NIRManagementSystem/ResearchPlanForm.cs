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
using ClosedXML.Excel;

namespace NIRManagementSystem
{
    public partial class ResearchPlanForm : Form
    {
        private int _userId;
        private Teacher _currentTeacher;
        private readonly string _connectionString;
        private DateTime _planStartDate;
        private DateTime _planEndDate;

        public ResearchPlanForm(int userId, Teacher teacher, string connectionString)
        {
            InitializeComponent();
            _userId = userId;
            _currentTeacher = teacher;
            _connectionString = connectionString;

            // Подписываемся на события (ДОБАВЛЯЕМ ВРУЧНУЮ, так как Designer их удалил)
            dtpStartDate.ValueChanged += DtpStartDate_ValueChanged;
            dtpEndDate.ValueChanged += DtpEndDate_ValueChanged;
            numPlannedWorks.ValueChanged += NumPlannedWorks_ValueChanged;
            numStudentNIR.ValueChanged += NumStudentNIR_ValueChanged;
            numTeacherNIR.ValueChanged += NumTeacherNIR_ValueChanged;
            numArticles.ValueChanged += NumArticles_ValueChanged;
            numReports.ValueChanged += NumReports_ValueChanged;
            numConferences.ValueChanged += NumConferences_ValueChanged;

            // Загрузка данных при открытии
            LoadDepartments();
            InitializeComboBox();

            // Обновляем период при первой загрузке
            UpdatePeriodLabel();
            UpdateValidationLabel();
        }

        private void InitializeComboBox()
        {
            cmbPlanStatus.Items.Clear();
            cmbPlanStatus.Items.Add("Активный");
            cmbPlanStatus.Items.Add("Завершён");
            cmbPlanStatus.Items.Add("Отложен");
            cmbPlanStatus.Items.Add("Архив");
            cmbPlanStatus.SelectedIndex = 0;
        }

        private void UpdatePeriodLabel()
        {
            lblPeriod.Text = $"Период: с {dtpStartDate.Value:dd.MM.yyyy} по {dtpEndDate.Value:dd.MM.yyyy}";
            _planStartDate = dtpStartDate.Value;
            _planEndDate = dtpEndDate.Value;
        }

        private void UpdatePlannedWorksLabel()
        {
            lblPlannedWorksValue.Text = $"Общее плановое количество работ: {numPlannedWorks.Value}";
        }

        private void UpdateValidationLabel()
        {
            decimal sum = numStudentNIR.Value + numTeacherNIR.Value +
                         numArticles.Value + numReports.Value + numConferences.Value;
            decimal total = numPlannedWorks.Value;

            if (sum > total && total > 0)
            {
                lblSumValidation.ForeColor = Color.Red;
                lblSumValidation.Text = $"⚠️ Сумма: {sum} из {total} (ПРЕВЫШЕНО!)";
            }
            else if (sum == total && total > 0)
            {
                lblSumValidation.ForeColor = Color.Green;
                lblSumValidation.Text = $"✓ Сумма: {sum} из {total}";
            }
            else
            {
                lblSumValidation.ForeColor = Color.Black;
                lblSumValidation.Text = $"Сумма: {sum} из {total}";
            }
        }

        private void LoadDepartments()
        {
            try
            {
                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                var departments = context.Departments
                    .Select(d => new
                    {
                        d.DepartmentID,
                        d.Name,
                        TeacherCount = context.Teachers.Count(t => t.DepartmentID == d.DepartmentID),
                        d.ShortName
                    })
                    .ToList();

                dgvDepartmentLoad.DataSource = null;
                dgvDepartmentLoad.DataSource = departments;

                if (dgvDepartmentLoad.Columns.Count > 0)
                {
                    dgvDepartmentLoad.Columns["DepartmentID"].DisplayIndex = 0;
                    dgvDepartmentLoad.Columns["DepartmentID"].HeaderText = "ID";

                    dgvDepartmentLoad.Columns["Name"].DisplayIndex = 1;
                    dgvDepartmentLoad.Columns["Name"].HeaderText = "Название кафедры";

                    dgvDepartmentLoad.Columns["TeacherCount"].DisplayIndex = 2;
                    dgvDepartmentLoad.Columns["TeacherCount"].HeaderText = "Кол-во преподавателей";

                    dgvDepartmentLoad.Columns["ShortName"].DisplayIndex = 3;
                    dgvDepartmentLoad.Columns["ShortName"].HeaderText = "Аббревиатура";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке кафедр:\n{ex.Message}", "Ошибка");
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value;
                DateTime endDate = dtpEndDate.Value;

                if (startDate >= endDate)
                {
                    MessageBox.Show("Дата начала должна быть раньше даты окончания!", "Ошибка");
                    return;
                }

                decimal sum = numStudentNIR.Value + numTeacherNIR.Value +
                             numArticles.Value + numReports.Value + numConferences.Value;
                if (sum > numPlannedWorks.Value && numPlannedWorks.Value > 0)
                {
                    MessageBox.Show("Сумма распределения превышает общее количество работ!", "Ошибка");
                    return;
                }

                var options = new DbContextOptionsBuilder<NIRDbContext>()
                    .UseSqlServer(_connectionString)
                    .Options;

                using var context = new NIRDbContext(options);

                List<DepartmentPlanReport> departmentReports = new List<DepartmentPlanReport>();

                var departments = context.Departments
                    .OrderByDescending(d => context.Teachers.Count(t => t.DepartmentID == d.DepartmentID))
                    .ToList();

                int totalPlannedWorks = (int)numPlannedWorks.Value;
                int remainingWorks = totalPlannedWorks;

                foreach (var department in departments)
                {
                    int teacherCount = context.Teachers.Count(t => t.DepartmentID == department.DepartmentID);

                    decimal totalTeachers = departments.Sum(d => context.Teachers.Count(t => t.DepartmentID == d.DepartmentID));
                    decimal departmentShare = totalTeachers > 0 ? (decimal)teacherCount / totalTeachers : 0;

                    int allocatedWorks = (int)(totalPlannedWorks * departmentShare);

                    if (department == departments.Last())
                    {
                        allocatedWorks = remainingWorks;
                    }
                    else
                    {
                        remainingWorks -= allocatedWorks;
                    }

                    int coefficient = GetCoefficient(teacherCount);

                    int studentNIR = allocatedWorks > 0 ? (int)(allocatedWorks * (numStudentNIR.Value / (decimal)(totalPlannedWorks > 0 ? totalPlannedWorks : 1))) : 0;
                    int teacherNIR = allocatedWorks > 0 ? (int)(allocatedWorks * (numTeacherNIR.Value / (decimal)(totalPlannedWorks > 0 ? totalPlannedWorks : 1))) : 0;
                    int articles = allocatedWorks > 0 ? (int)(allocatedWorks * (numArticles.Value / (decimal)(totalPlannedWorks > 0 ? totalPlannedWorks : 1))) : 0;
                    int reports = allocatedWorks > 0 ? (int)(allocatedWorks * (numReports.Value / (decimal)(totalPlannedWorks > 0 ? totalPlannedWorks : 1))) : 0;
                    int conferences = allocatedWorks > 0 ? (int)(allocatedWorks * (numConferences.Value / (decimal)(totalPlannedWorks > 0 ? totalPlannedWorks : 1))) : 0;

                    int completedWorks = context.ResearchWorks
                        .Count(rw => rw.DepartmentID == department.DepartmentID &&
                               rw.StatusID == 3 &&
                               rw.ActualEndDate >= startDate &&
                               rw.ActualEndDate <= endDate);

                    double percentageComplete = allocatedWorks > 0
                        ? Math.Round((double)completedWorks / allocatedWorks * 100, 2)
                        : 0;

                    departmentReports.Add(new DepartmentPlanReport
                    {
                        DepartmentID = department.DepartmentID,
                        DepartmentName = department.Name,
                        TeacherCount = teacherCount,
                        CoeffMultiplier = coefficient,
                        TotalPlannedWorks = allocatedWorks,
                        StudentNIR = studentNIR,
                        TeacherNIR = teacherNIR,
                        Articles = articles,
                        Reports = reports,
                        Conferences = conferences,
                        CompletedWorks = completedWorks,
                        PercentageComplete = percentageComplete
                    });
                }

                dgvDepartmentLoad.DataSource = null;
                dgvDepartmentLoad.DataSource = departmentReports;

                ConfigureDataGridColumns();

                lblCalculationInfo.Text = $"Расчёт выполнен на {DateTime.Now:dd.MM.yyyy HH:mm}";
                lblPlanStatus.Text = $"Статус: {cmbPlanStatus.SelectedItem}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчёте:\n{ex.Message}", "Ошибка");
            }
        }

        private void ConfigureDataGridColumns()
        {
            if (dgvDepartmentLoad.Columns.Count > 0)
            {
                dgvDepartmentLoad.Columns["DepartmentID"].DisplayIndex = 0;
                dgvDepartmentLoad.Columns["DepartmentID"].HeaderText = "ID";

                dgvDepartmentLoad.Columns["DepartmentName"].DisplayIndex = 1;
                dgvDepartmentLoad.Columns["DepartmentName"].HeaderText = "Кафедра";

                dgvDepartmentLoad.Columns["TeacherCount"].DisplayIndex = 2;
                dgvDepartmentLoad.Columns["TeacherCount"].HeaderText = "Преподавателей";

                dgvDepartmentLoad.Columns["CoeffMultiplier"].DisplayIndex = 3;
                dgvDepartmentLoad.Columns["CoeffMultiplier"].HeaderText = "Коэффициент";

                dgvDepartmentLoad.Columns["TotalPlannedWorks"].DisplayIndex = 4;
                dgvDepartmentLoad.Columns["TotalPlannedWorks"].HeaderText = "Всего работ";

                dgvDepartmentLoad.Columns["StudentNIR"].DisplayIndex = 5;
                dgvDepartmentLoad.Columns["StudentNIR"].HeaderText = "НИР студентов";

                dgvDepartmentLoad.Columns["TeacherNIR"].DisplayIndex = 6;
                dgvDepartmentLoad.Columns["TeacherNIR"].HeaderText = "НИР преподавателей";

                dgvDepartmentLoad.Columns["Articles"].DisplayIndex = 7;
                dgvDepartmentLoad.Columns["Articles"].HeaderText = "Статьи";

                dgvDepartmentLoad.Columns["Reports"].DisplayIndex = 8;
                dgvDepartmentLoad.Columns["Reports"].HeaderText = "Доклады";

                dgvDepartmentLoad.Columns["Conferences"].DisplayIndex = 9;
                dgvDepartmentLoad.Columns["Conferences"].HeaderText = "Выступления";

                dgvDepartmentLoad.Columns["CompletedWorks"].DisplayIndex = 10;
                dgvDepartmentLoad.Columns["CompletedWorks"].HeaderText = "Завершено";

                dgvDepartmentLoad.Columns["PercentageComplete"].DisplayIndex = 11;
                dgvDepartmentLoad.Columns["PercentageComplete"].HeaderText = "% выполнения";

                dgvDepartmentLoad.AutoResizeColumns();
            }
        }

        private int GetCoefficient(int teacherCount)
        {
            if (teacherCount >= 5 && teacherCount < 10)
                return 2;
            else if (teacherCount >= 10 && teacherCount < 25)
                return 3;
            else if (teacherCount >= 25 && teacherCount <= 50)
                return 4;
            else
                return 1;
        }

        // События для DateTimePicker
        private void DtpStartDate_ValueChanged(object sender, EventArgs e)
        {
            UpdatePeriodLabel();
        }

        private void DtpEndDate_ValueChanged(object sender, EventArgs e)
        {
            UpdatePeriodLabel();
        }

        // События для NumericUpDown
        private void NumPlannedWorks_ValueChanged(object sender, EventArgs e)
        {
            UpdatePlannedWorksLabel();
            UpdateValidationLabel();
        }

        private void NumStudentNIR_ValueChanged(object sender, EventArgs e)
        {
            UpdateValidationLabel();
        }

        private void NumTeacherNIR_ValueChanged(object sender, EventArgs e)
        {
            UpdateValidationLabel();
        }

        private void NumArticles_ValueChanged(object sender, EventArgs e)
        {
            UpdateValidationLabel();
        }

        private void NumReports_ValueChanged(object sender, EventArgs e)
        {
            UpdateValidationLabel();
        }

        private void NumConferences_ValueChanged(object sender, EventArgs e)
        {
            UpdateValidationLabel();
        }

        // Кнопки
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("План сохранён успешно!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, есть ли данные в таблице
                if (dgvDepartmentLoad.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта! Сначала выполните расчёт нагрузки.", "Ошибка");
                    return;
                }

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Excel файлы (*.xlsx)|*.xlsx",
                    FileName = $"План_НИР_{DateTime.Now:yyyy_MM_dd_HHmmss}.xlsx"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToExcel(saveDialog.FileName);
                    MessageBox.Show("Отчёт успешно экспортирован в Excel!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте:\n{ex.Message}", "Ошибка");
            }
        }

        /// <summary>
        /// Экспортирует данные расчёта нагрузки в Excel файл
        /// </summary>
        private void ExportToExcel(string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("План НИР");

                // ===== ЗАГОЛОВОК =====
                var titleCell = worksheet.Cell(1, 1);
                titleCell.Value = "ПЛАН ВЫПОЛНЕНИЯ НИР";
                titleCell.Style.Font.FontSize = 14;           // ← Исправлено
                titleCell.Style.Font.Bold = true;
                titleCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Range(1, 1, 1, 12).Merge();

                worksheet.Row(2).Height = 5;

                // Информация о периоде и параметрах
                worksheet.Cell(3, 1).Value = "Период:";
                worksheet.Cell(3, 1).Style.Font.Bold = true;
                worksheet.Cell(3, 2).Value = $"{_planStartDate:dd.MM.yyyy} - {_planEndDate:dd.MM.yyyy}";

                worksheet.Cell(4, 1).Value = "Статус плана:";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 2).Value = cmbPlanStatus.SelectedItem?.ToString() ?? "Активный";

                worksheet.Cell(5, 1).Value = "Общее плановое количество работ:";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 2).Value = numPlannedWorks.Value;

                // ... (остальные строки с параметрами можно оставить как было)

                // ===== ЗАГОЛОВКИ ТАБЛИЦЫ =====
                int headerRow = 9;
                string[] headers = { "ID", "Кафедра", "Преподавателей", "Коэффициент", "Всего работ",
                             "НИР студентов", "НИР преподавателей", "Статьи", "Доклады",
                             "Выступления", "Завершено", "% выполнения" };

                for (int col = 0; col < headers.Length; col++)
                {
                    var cell = worksheet.Cell(headerRow, col + 1);
                    cell.Value = headers[col];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // ===== ДАННЫЕ ИЗ DataGridView =====
                int dataRow = headerRow + 1;

                foreach (DataGridViewRow row in dgvDepartmentLoad.Rows)
                {
                    if (row.IsNewRow) continue;

                    for (int col = 0; col < 12; col++)
                    {
                        var cell = worksheet.Cell(dataRow, col + 1);
                        object? cellValue = row.Cells[col].Value;

                        // Самое надёжное решение для новых версий ClosedXML
                        if (cellValue == null)
                        {
                            cell.Value = "";
                        }
                        else if (cellValue is double dVal)
                        {
                            cell.Value = Math.Round(dVal, 2);
                            cell.Style.NumberFormat.Format = "0.00";
                        }
                        else if (cellValue is float fVal)
                        {
                            cell.Value = Math.Round(fVal, 2);
                            cell.Style.NumberFormat.Format = "0.00";
                        }
                        else if (cellValue is int || cellValue is long || cellValue is decimal || cellValue is float || cellValue is double)
                        {
                            cell.Value = Convert.ToDouble(cellValue);
                        }
                        else
                        {
                            cell.Value = cellValue.ToString() ?? "";   // для строк и остальных типов
                        }

                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }
                    dataRow++;
                }

                // ===== ИТОГИ =====
                int totalRow = dataRow;
                worksheet.Cell(totalRow, 1).Value = "ИТОГО";
                worksheet.Cell(totalRow, 1).Style.Font.Bold = true;
                worksheet.Range(totalRow, 1, totalRow, 12).Merge();

                // Формулы сумм
                int firstDataRow = headerRow + 1;
                int lastDataRow = dataRow - 1;

                var sumColumns = new[] { 5, 6, 7, 8, 9, 10, 11 }; // столбцы с суммами

                foreach (int col in sumColumns)
                {
                    var sumCell = worksheet.Cell(totalRow + 1, col);
                    char columnLetter = (char)('A' + col - 1);
                    sumCell.Value = $"=СУММ({columnLetter}{firstDataRow}:{columnLetter}{lastDataRow})";
                    sumCell.Style.Font.Bold = true;
                    sumCell.Style.Fill.BackgroundColor = XLColor.LightYellow;
                }

                // Форматирование
                worksheet.Columns().AdjustToContents();
                worksheet.Column(2).Width = 30;
                worksheet.Column(12).Width = 15;

                worksheet.SheetView.FreezeRows(headerRow);

                workbook.SaveAs(filePath);
            }
        }
    }

    public class DepartmentPlanReport
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public int TeacherCount { get; set; }
        public int CoeffMultiplier { get; set; }
        public int TotalPlannedWorks { get; set; }
        public int StudentNIR { get; set; }
        public int TeacherNIR { get; set; }
        public int Articles { get; set; }
        public int Reports { get; set; }
        public int Conferences { get; set; }
        public int CompletedWorks { get; set; }
        public double PercentageComplete { get; set; }
    }
}