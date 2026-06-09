namespace NIRManagementSystem
{
    partial class ResearchPlanForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            headerPanel = new Panel();
            lblSumValidation = new Label();
            lblPlannedWorksValue = new Label();
            lblCalculationInfo = new Label();
            lblPlanStatus = new Label();
            lblPeriod = new Label();
            gbPeriod = new GroupBox();
            cmbPlanStatus = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            numPlannedWorks = new NumericUpDown();
            btnCalculate = new Button();
            dtpEndDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDate = new Label();
            dgvDepartmentLoad = new DataGridView();
            bottomPanel = new Panel();
            lblDistributionInfo = new Label();
            btnExport = new Button();
            btnCancel = new Button();
            btnSave = new Button();
            gbWorkTypeDistribution = new GroupBox();
            numConferences = new NumericUpDown();
            lblConferences = new Label();
            numReports = new NumericUpDown();
            lblReports = new Label();
            numArticles = new NumericUpDown();
            lblArticles = new Label();
            numTeacherNIR = new NumericUpDown();
            lblTeacherNIR = new Label();
            numStudentNIR = new NumericUpDown();
            lblStudentNIR = new Label();
            headerPanel.SuspendLayout();
            gbPeriod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPlannedWorks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDepartmentLoad).BeginInit();
            bottomPanel.SuspendLayout();
            gbWorkTypeDistribution.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numConferences).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numReports).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numArticles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTeacherNIR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStudentNIR).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = SystemColors.HotTrack;
            headerPanel.Controls.Add(lblSumValidation);
            headerPanel.Controls.Add(lblPlannedWorksValue);
            headerPanel.Controls.Add(lblCalculationInfo);
            headerPanel.Controls.Add(lblPlanStatus);
            headerPanel.Controls.Add(lblPeriod);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1182, 100);
            headerPanel.TabIndex = 0;
            // 
            // lblSumValidation
            // 
            lblSumValidation.AutoSize = true;
            lblSumValidation.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblSumValidation.Location = new Point(450, 64);
            lblSumValidation.Name = "lblSumValidation";
            lblSumValidation.Size = new Size(125, 25);
            lblSumValidation.TabIndex = 4;
            lblSumValidation.Text = "Сумма: 0 из 0";
            // 
            // lblPlannedWorksValue
            // 
            lblPlannedWorksValue.AutoSize = true;
            lblPlannedWorksValue.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblPlannedWorksValue.Location = new Point(20, 65);
            lblPlannedWorksValue.Name = "lblPlannedWorksValue";
            lblPlannedWorksValue.Size = new Size(337, 25);
            lblPlannedWorksValue.TabIndex = 3;
            lblPlannedWorksValue.Text = "Общее плановое количество работ: 0";
            // 
            // lblCalculationInfo
            // 
            lblCalculationInfo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblCalculationInfo.Location = new Point(20, 40);
            lblCalculationInfo.Name = "lblCalculationInfo";
            lblCalculationInfo.Size = new Size(500, 25);
            lblCalculationInfo.TabIndex = 2;
            lblCalculationInfo.Text = "///";
            // 
            // lblPlanStatus
            // 
            lblPlanStatus.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblPlanStatus.Location = new Point(450, 15);
            lblPlanStatus.Name = "lblPlanStatus";
            lblPlanStatus.Size = new Size(300, 25);
            lblPlanStatus.TabIndex = 1;
            lblPlanStatus.Text = "Статус: Активный";
            // 
            // lblPeriod
            // 
            lblPeriod.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblPeriod.Location = new Point(20, 15);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(400, 25);
            lblPeriod.TabIndex = 0;
            lblPeriod.Text = "Период: с [дата] по [дата]";
            // 
            // gbPeriod
            // 
            gbPeriod.Controls.Add(cmbPlanStatus);
            gbPeriod.Controls.Add(label2);
            gbPeriod.Controls.Add(label1);
            gbPeriod.Controls.Add(numPlannedWorks);
            gbPeriod.Controls.Add(btnCalculate);
            gbPeriod.Controls.Add(dtpEndDate);
            gbPeriod.Controls.Add(lblEndDate);
            gbPeriod.Controls.Add(dtpStartDate);
            gbPeriod.Controls.Add(lblStartDate);
            gbPeriod.Location = new Point(20, 120);
            gbPeriod.Name = "gbPeriod";
            gbPeriod.Size = new Size(547, 150);
            gbPeriod.TabIndex = 1;
            gbPeriod.TabStop = false;
            gbPeriod.Text = "Установка периода плана";
            // 
            // cmbPlanStatus
            // 
            cmbPlanStatus.FormattingEnabled = true;
            cmbPlanStatus.Location = new Point(369, 65);
            cmbPlanStatus.Name = "cmbPlanStatus";
            cmbPlanStatus.Size = new Size(165, 28);
            cmbPlanStatus.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(262, 70);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 7;
            label2.Text = "Статус плана:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(262, 31);
            label1.Name = "label1";
            label1.Size = new Size(131, 20);
            label1.TabIndex = 6;
            label1.Text = "Количетво работ:";
            // 
            // numPlannedWorks
            // 
            numPlannedWorks.Location = new Point(415, 28);
            numPlannedWorks.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPlannedWorks.Name = "numPlannedWorks";
            numPlannedWorks.Size = new Size(119, 27);
            numPlannedWorks.TabIndex = 5;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(15, 110);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(200, 30);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Рассчитать нагрузку";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(147, 65);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(100, 27);
            dtpEndDate.TabIndex = 3;
            // 
            // lblEndDate
            // 
            lblEndDate.Location = new Point(15, 70);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(126, 21);
            lblEndDate.TabIndex = 2;
            lblEndDate.Text = "Дата окончания:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(147, 25);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(100, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // lblStartDate
            // 
            lblStartDate.Location = new Point(15, 30);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(100, 25);
            lblStartDate.TabIndex = 0;
            lblStartDate.Text = "Дата начала:";
            // 
            // dgvDepartmentLoad
            // 
            dgvDepartmentLoad.AllowUserToAddRows = false;
            dgvDepartmentLoad.AllowUserToDeleteRows = false;
            dgvDepartmentLoad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDepartmentLoad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepartmentLoad.Location = new Point(20, 290);
            dgvDepartmentLoad.Name = "dgvDepartmentLoad";
            dgvDepartmentLoad.ReadOnly = true;
            dgvDepartmentLoad.RowHeadersWidth = 51;
            dgvDepartmentLoad.Size = new Size(1150, 166);
            dgvDepartmentLoad.TabIndex = 2;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = SystemColors.GradientActiveCaption;
            bottomPanel.Controls.Add(lblDistributionInfo);
            bottomPanel.Controls.Add(btnExport);
            bottomPanel.Controls.Add(btnCancel);
            bottomPanel.Controls.Add(btnSave);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 462);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(1182, 52);
            bottomPanel.TabIndex = 3;
            // 
            // lblDistributionInfo
            // 
            lblDistributionInfo.AutoSize = true;
            lblDistributionInfo.Location = new Point(583, 17);
            lblDistributionInfo.Name = "lblDistributionInfo";
            lblDistributionInfo.Size = new Size(587, 20);
            lblDistributionInfo.TabIndex = 10;
            lblDistributionInfo.Text = "Распределение работ по кафедрам с приоритетом по количеству преподавателей";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(280, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 35);
            btnExport.TabIndex = 2;
            btnExport.Text = "📄 Экспорт";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(150, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "✕ Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(20, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // gbWorkTypeDistribution
            // 
            gbWorkTypeDistribution.Controls.Add(numConferences);
            gbWorkTypeDistribution.Controls.Add(lblConferences);
            gbWorkTypeDistribution.Controls.Add(numReports);
            gbWorkTypeDistribution.Controls.Add(lblReports);
            gbWorkTypeDistribution.Controls.Add(numArticles);
            gbWorkTypeDistribution.Controls.Add(lblArticles);
            gbWorkTypeDistribution.Controls.Add(numTeacherNIR);
            gbWorkTypeDistribution.Controls.Add(lblTeacherNIR);
            gbWorkTypeDistribution.Controls.Add(numStudentNIR);
            gbWorkTypeDistribution.Controls.Add(lblStudentNIR);
            gbWorkTypeDistribution.Location = new Point(603, 118);
            gbWorkTypeDistribution.Name = "gbWorkTypeDistribution";
            gbWorkTypeDistribution.Size = new Size(547, 150);
            gbWorkTypeDistribution.TabIndex = 4;
            gbWorkTypeDistribution.TabStop = false;
            gbWorkTypeDistribution.Text = "Распределение по типам работ";
            // 
            // numConferences
            // 
            numConferences.AutoSize = true;
            numConferences.Location = new Point(454, 34);
            numConferences.Name = "numConferences";
            numConferences.Size = new Size(55, 27);
            numConferences.TabIndex = 9;
            // 
            // lblConferences
            // 
            lblConferences.AutoSize = true;
            lblConferences.Location = new Point(340, 39);
            lblConferences.Name = "lblConferences";
            lblConferences.Size = new Size(103, 20);
            lblConferences.TabIndex = 8;
            lblConferences.Text = "Выступления:";
            // 
            // numReports
            // 
            numReports.AutoSize = true;
            numReports.Location = new Point(375, 82);
            numReports.Name = "numReports";
            numReports.Size = new Size(55, 27);
            numReports.TabIndex = 7;
            // 
            // lblReports
            // 
            lblReports.AutoSize = true;
            lblReports.Location = new Point(232, 84);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(137, 20);
            lblReports.TabIndex = 6;
            lblReports.Text = "Научные доклады:";
            // 
            // numArticles
            // 
            numArticles.AutoSize = true;
            numArticles.Location = new Point(270, 37);
            numArticles.Name = "numArticles";
            numArticles.Size = new Size(55, 27);
            numArticles.TabIndex = 5;
            // 
            // lblArticles
            // 
            lblArticles.AutoSize = true;
            lblArticles.Location = new Point(206, 39);
            lblArticles.Name = "lblArticles";
            lblArticles.Size = new Size(58, 20);
            lblArticles.TabIndex = 4;
            lblArticles.Text = "Статьи:";
            // 
            // numTeacherNIR
            // 
            numTeacherNIR.AutoSize = true;
            numTeacherNIR.Location = new Point(173, 82);
            numTeacherNIR.Name = "numTeacherNIR";
            numTeacherNIR.Size = new Size(55, 27);
            numTeacherNIR.TabIndex = 3;
            // 
            // lblTeacherNIR
            // 
            lblTeacherNIR.AutoSize = true;
            lblTeacherNIR.Location = new Point(6, 84);
            lblTeacherNIR.Name = "lblTeacherNIR";
            lblTeacherNIR.Size = new Size(161, 20);
            lblTeacherNIR.TabIndex = 2;
            lblTeacherNIR.Text = "НИР преподавателей:";
            // 
            // numStudentNIR
            // 
            numStudentNIR.AutoSize = true;
            numStudentNIR.Location = new Point(126, 37);
            numStudentNIR.Name = "numStudentNIR";
            numStudentNIR.Size = new Size(55, 27);
            numStudentNIR.TabIndex = 1;
            // 
            // lblStudentNIR
            // 
            lblStudentNIR.AutoSize = true;
            lblStudentNIR.Location = new Point(6, 39);
            lblStudentNIR.Name = "lblStudentNIR";
            lblStudentNIR.Size = new Size(114, 20);
            lblStudentNIR.TabIndex = 0;
            lblStudentNIR.Text = "НИР студентов:";
            // 
            // ResearchPlanForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 514);
            Controls.Add(gbWorkTypeDistribution);
            Controls.Add(bottomPanel);
            Controls.Add(dgvDepartmentLoad);
            Controls.Add(gbPeriod);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "ResearchPlanForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "План выполнения НИР";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            gbPeriod.ResumeLayout(false);
            gbPeriod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPlannedWorks).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDepartmentLoad).EndInit();
            bottomPanel.ResumeLayout(false);
            bottomPanel.PerformLayout();
            gbWorkTypeDistribution.ResumeLayout(false);
            gbWorkTypeDistribution.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numConferences).EndInit();
            ((System.ComponentModel.ISupportInitialize)numReports).EndInit();
            ((System.ComponentModel.ISupportInitialize)numArticles).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTeacherNIR).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStudentNIR).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label lblCalculationInfo;
        private Label lblPlanStatus;
        private Label lblPeriod;
        private GroupBox gbPeriod;
        private DateTimePicker dtpStartDate;
        private Label lblStartDate;
        private Button btnCalculate;
        private DateTimePicker dtpEndDate;
        private Label lblEndDate;
        private DataGridView dgvDepartmentLoad;
        private Panel bottomPanel;
        private Button btnSave;
        private Button btnExport;
        private Button btnCancel;
        private Label lblPlannedWorksValue;
        private ComboBox cmbPlanStatus;
        private Label label2;
        private Label label1;
        private NumericUpDown numPlannedWorks;
        private GroupBox gbWorkTypeDistribution;
        private Label lblTeacherNIR;
        private NumericUpDown numStudentNIR;
        private Label lblStudentNIR;
        private Label lblConferences;
        private NumericUpDown numReports;
        private Label lblReports;
        private NumericUpDown numArticles;
        private Label lblArticles;
        private NumericUpDown numTeacherNIR;
        private Label lblSumValidation;
        private NumericUpDown numConferences;
        private Label lblDistributionInfo;
    }
}