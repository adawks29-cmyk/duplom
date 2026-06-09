using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NIRManagementSystem.Models.Entities;

namespace NIRManagementSystem
{
    public partial class ReportsForm : Form
    {
        private readonly string _connectionString;
        private readonly Teacher _supervisor;

        public ReportsForm(string connectionString, Teacher supervisor)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _supervisor = supervisor;
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            try
            {
                Report1Form form = new Report1Form(_connectionString, _supervisor);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            try
            {
                Report2Form form = new Report2Form(_connectionString, _supervisor);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}");
            }
        }

        private void btnReport3_Click(object sender, EventArgs e)
        {
            try
            {
                // TODO: Создать Report3Form
                MessageBox.Show("Форма Report3 ещё не создана", "Информация");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии формы:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
