namespace NIRManagementSystem
{
    partial class SupervisorMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SupervisorMainForm));
            headerPanel = new Panel();
            gbStats = new GroupBox();
            lblOverdue = new Label();
            lblCompleted = new Label();
            lblInWork = new Label();
            lblTotalNIR = new Label();
            lblPosition = new Label();
            lblDepartment = new Label();
            lblTeacherName = new Label();
            buttonPanel = new Panel();
            btnCreateNIR = new Button();
            btnPlan = new Button();
            btnClearSearch = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnReports = new Button();
            btnStages = new Button();
            btnSupervisedNIR = new Button();
            btnStudents = new Button();
            btnMyWorks = new Button();
            btnMyData = new Button();
            dgvData = new DataGridView();
            headerPanel.SuspendLayout();
            gbStats.SuspendLayout();
            buttonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = SystemColors.HotTrack;
            headerPanel.Controls.Add(gbStats);
            headerPanel.Controls.Add(lblPosition);
            headerPanel.Controls.Add(lblDepartment);
            headerPanel.Controls.Add(lblTeacherName);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(982, 150);
            headerPanel.TabIndex = 0;
            // 
            // gbStats
            // 
            gbStats.BackColor = SystemColors.Highlight;
            gbStats.Controls.Add(lblOverdue);
            gbStats.Controls.Add(lblCompleted);
            gbStats.Controls.Add(lblInWork);
            gbStats.Controls.Add(lblTotalNIR);
            gbStats.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gbStats.Location = new Point(600, 30);
            gbStats.Name = "gbStats";
            gbStats.Size = new Size(350, 100);
            gbStats.TabIndex = 3;
            gbStats.TabStop = false;
            gbStats.Text = "📊 СТАТИСТИКА";
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblOverdue.Location = new Point(180, 55);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(161, 23);
            lblOverdue.TabIndex = 3;
            lblOverdue.Text = "⚠️ Просрочено: 0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblCompleted.Location = new Point(180, 30);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(152, 23);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "✅ Завершено: 0";
            // 
            // lblInWork
            // 
            lblInWork.AutoSize = true;
            lblInWork.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblInWork.Location = new Point(20, 55);
            lblInWork.Name = "lblInWork";
            lblInWork.Size = new Size(132, 23);
            lblInWork.TabIndex = 1;
            lblInWork.Text = "⚙️ В работе: 0";
            // 
            // lblTotalNIR
            // 
            lblTotalNIR.AutoSize = true;
            lblTotalNIR.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblTotalNIR.Location = new Point(20, 30);
            lblTotalNIR.Name = "lblTotalNIR";
            lblTotalNIR.Size = new Size(144, 23);
            lblTotalNIR.TabIndex = 0;
            lblTotalNIR.Text = "📚 Всего НИР: 0";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPosition.ForeColor = SystemColors.Control;
            lblPosition.Location = new Point(25, 80);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(59, 25);
            lblPosition.TabIndex = 2;
            lblPosition.Text = "label1";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDepartment.ForeColor = SystemColors.Control;
            lblDepartment.Location = new Point(25, 55);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(59, 25);
            lblDepartment.TabIndex = 1;
            lblDepartment.Text = "label1";
            // 
            // lblTeacherName
            // 
            lblTeacherName.AutoSize = true;
            lblTeacherName.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTeacherName.ForeColor = SystemColors.ButtonHighlight;
            lblTeacherName.Location = new Point(25, 20);
            lblTeacherName.Name = "lblTeacherName";
            lblTeacherName.Size = new Size(96, 38);
            lblTeacherName.TabIndex = 0;
            lblTeacherName.Text = "label1";
            // 
            // buttonPanel
            // 
            buttonPanel.BackColor = Color.BlanchedAlmond;
            buttonPanel.BackgroundImage = (Image)resources.GetObject("buttonPanel.BackgroundImage");
            buttonPanel.Controls.Add(btnCreateNIR);
            buttonPanel.Controls.Add(btnPlan);
            buttonPanel.Controls.Add(btnClearSearch);
            buttonPanel.Controls.Add(lblSearch);
            buttonPanel.Controls.Add(txtSearch);
            buttonPanel.Controls.Add(btnReports);
            buttonPanel.Controls.Add(btnStages);
            buttonPanel.Controls.Add(btnSupervisedNIR);
            buttonPanel.Controls.Add(btnStudents);
            buttonPanel.Controls.Add(btnMyWorks);
            buttonPanel.Controls.Add(btnMyData);
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.Location = new Point(0, 150);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(982, 129);
            buttonPanel.TabIndex = 1;
            // 
            // btnCreateNIR
            // 
            btnCreateNIR.BackColor = Color.BlanchedAlmond;
            btnCreateNIR.Location = new Point(202, 94);
            btnCreateNIR.Name = "btnCreateNIR";
            btnCreateNIR.Size = new Size(149, 29);
            btnCreateNIR.TabIndex = 10;
            btnCreateNIR.Text = "➕ Создать НИР";
            btnCreateNIR.UseVisualStyleBackColor = false;
            btnCreateNIR.Click += btnCreateNIR_Click;
            // 
            // btnPlan
            // 
            btnPlan.BackColor = Color.BlanchedAlmond;
            btnPlan.Location = new Point(20, 94);
            btnPlan.Name = "btnPlan";
            btnPlan.Size = new Size(176, 29);
            btnPlan.TabIndex = 9;
            btnPlan.Text = "📋 План выполнения";
            btnPlan.UseVisualStyleBackColor = false;
            btnPlan.Click += btnPlan_Click;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(832, 49);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(138, 29);
            btnClearSearch.TabIndex = 8;
            btnClearSearch.Text = "✖ Очистить";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(609, 17);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(55, 20);
            lblSearch.TabIndex = 7;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(670, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Поиск по названию, шифру...";
            txtSearch.Size = new Size(300, 27);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.BlanchedAlmond;
            btnReports.Location = new Point(308, 51);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(93, 35);
            btnReports.TabIndex = 5;
            btnReports.Text = "📤 Отчеты";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnStages
            // 
            btnStages.BackColor = Color.BlanchedAlmond;
            btnStages.Location = new Point(20, 50);
            btnStages.Name = "btnStages";
            btnStages.Size = new Size(160, 35);
            btnStages.TabIndex = 4;
            btnStages.Text = "📋 Контроль этапов";
            btnStages.UseVisualStyleBackColor = false;
            btnStages.Click += btnStages_Click;
            // 
            // btnSupervisedNIR
            // 
            btnSupervisedNIR.BackColor = Color.BlanchedAlmond;
            btnSupervisedNIR.Location = new Point(186, 49);
            btnSupervisedNIR.Name = "btnSupervisedNIR";
            btnSupervisedNIR.Size = new Size(116, 35);
            btnSupervisedNIR.TabIndex = 3;
            btnSupervisedNIR.Text = "📊 Все НИР";
            btnSupervisedNIR.UseVisualStyleBackColor = false;
            btnSupervisedNIR.Click += btnSupervisedNIR_Click;
            // 
            // btnStudents
            // 
            btnStudents.BackColor = Color.BlanchedAlmond;
            btnStudents.Location = new Point(330, 10);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(154, 35);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "👨‍🎓 Студенты";
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnMyWorks
            // 
            btnMyWorks.BackColor = Color.BlanchedAlmond;
            btnMyWorks.Location = new Point(166, 9);
            btnMyWorks.Name = "btnMyWorks";
            btnMyWorks.Size = new Size(158, 35);
            btnMyWorks.TabIndex = 1;
            btnMyWorks.Text = "📚 Преподаватели";
            btnMyWorks.UseVisualStyleBackColor = false;
            btnMyWorks.Click += btnMyWorks_Click;
            // 
            // btnMyData
            // 
            btnMyData.BackColor = Color.BlanchedAlmond;
            btnMyData.Location = new Point(20, 10);
            btnMyData.Name = "btnMyData";
            btnMyData.Size = new Size(140, 35);
            btnMyData.TabIndex = 0;
            btnMyData.Text = "👤 Мои данные";
            btnMyData.UseVisualStyleBackColor = false;
            btnMyData.Click += btnMyData_Click;
            // 
            // dgvData
            // 
            dgvData.BackgroundColor = SystemColors.ActiveCaption;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Dock = DockStyle.Fill;
            dgvData.Location = new Point(0, 279);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(982, 274);
            dgvData.TabIndex = 2;
            dgvData.CellDoubleClick += dgvData_CellDoubleClick;
            // 
            // SupervisorMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 553);
            Controls.Add(dgvData);
            Controls.Add(buttonPanel);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SupervisorMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Личный кабинет научного руководителя";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            gbStats.ResumeLayout(false);
            gbStats.PerformLayout();
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private GroupBox gbStats;
        private Label lblTotalNIR;
        private Label lblPosition;
        private Label lblDepartment;
        private Label lblTeacherName;
        private Label lblOverdue;
        private Label lblCompleted;
        private Label lblInWork;
        private Panel buttonPanel;
        private Button btnStages;
        private Button btnSupervisedNIR;
        private Button btnStudents;
        private Button btnMyWorks;
        private Button btnMyData;
        private Button btnReports;
        private DataGridView dgvData;
        private TextBox txtSearch;
        private Button btnClearSearch;
        private Label lblSearch;
        private Button btnPlan;
        private Button btnCreateNIR;
    }
}