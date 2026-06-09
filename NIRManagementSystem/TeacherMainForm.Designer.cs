namespace NIRManagementSystem
{
    partial class TeacherMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TeacherMainForm));
            mainPanel = new TableLayoutPanel();
            headerPanel = new Panel();
            lblPosition = new Label();
            lblDepartment = new Label();
            lblTeacherName = new Label();
            gbStats = new GroupBox();
            lblOverdue = new Label();
            lblCompleted = new Label();
            lblInWork = new Label();
            lblTotalNIR = new Label();
            buttonPanel = new Panel();
            btnCreateNIR = new Button();
            btnClearSearch = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnStages = new Button();
            btnStudents = new Button();
            btnSupervisedNIR = new Button();
            btnUploadWork = new Button();
            btnMyWorks = new Button();
            btnMyData = new Button();
            contentPanel = new Panel();
            dgvMyWorks = new DataGridView();
            mainPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            gbStats.SuspendLayout();
            buttonPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyWorks).BeginInit();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.ColumnCount = 1;
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainPanel.Controls.Add(headerPanel, 0, 0);
            mainPanel.Controls.Add(buttonPanel, 0, 1);
            mainPanel.Controls.Add(contentPanel, 0, 2);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.RowCount = 3;
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 61.43345F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 38.56655F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 281F));
            mainPanel.Size = new Size(982, 553);
            mainPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = SystemColors.HotTrack;
            headerPanel.Controls.Add(lblPosition);
            headerPanel.Controls.Add(lblDepartment);
            headerPanel.Controls.Add(lblTeacherName);
            headerPanel.Controls.Add(gbStats);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(3, 3);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(976, 161);
            headerPanel.TabIndex = 0;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(31, 130);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(50, 20);
            lblPosition.TabIndex = 3;
            lblPosition.Text = "label1";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(31, 94);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(50, 20);
            lblDepartment.TabIndex = 2;
            lblDepartment.Text = "label1";
            // 
            // lblTeacherName
            // 
            lblTeacherName.AutoSize = true;
            lblTeacherName.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTeacherName.Location = new Point(25, 38);
            lblTeacherName.Name = "lblTeacherName";
            lblTeacherName.Size = new Size(96, 38);
            lblTeacherName.TabIndex = 1;
            lblTeacherName.Text = "label1";
            // 
            // gbStats
            // 
            gbStats.BackColor = SystemColors.MenuHighlight;
            gbStats.Controls.Add(lblOverdue);
            gbStats.Controls.Add(lblCompleted);
            gbStats.Controls.Add(lblInWork);
            gbStats.Controls.Add(lblTotalNIR);
            gbStats.ForeColor = SystemColors.ControlLightLight;
            gbStats.Location = new Point(534, 38);
            gbStats.Name = "gbStats";
            gbStats.Size = new Size(419, 95);
            gbStats.TabIndex = 0;
            gbStats.TabStop = false;
            gbStats.Text = "📊 СТАТИСТИКА";
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.ForeColor = Color.OrangeRed;
            lblOverdue.Location = new Point(228, 62);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(137, 20);
            lblOverdue.TabIndex = 3;
            lblOverdue.Text = "⚠️ Просрочено: 0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(228, 31);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(128, 20);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "✅ Завершено: 0";
            // 
            // lblInWork
            // 
            lblInWork.AutoSize = true;
            lblInWork.Location = new Point(29, 62);
            lblInWork.Name = "lblInWork";
            lblInWork.Size = new Size(111, 20);
            lblInWork.TabIndex = 1;
            lblInWork.Text = "⚙️ В работе: 0";
            // 
            // lblTotalNIR
            // 
            lblTotalNIR.AutoSize = true;
            lblTotalNIR.Location = new Point(29, 31);
            lblTotalNIR.Name = "lblTotalNIR";
            lblTotalNIR.Size = new Size(120, 20);
            lblTotalNIR.TabIndex = 0;
            lblTotalNIR.Text = "📚 Всего НИР: 0";
            // 
            // buttonPanel
            // 
            buttonPanel.BackColor = Color.LightGray;
            buttonPanel.BackgroundImage = (Image)resources.GetObject("buttonPanel.BackgroundImage");
            buttonPanel.Controls.Add(btnCreateNIR);
            buttonPanel.Controls.Add(btnClearSearch);
            buttonPanel.Controls.Add(lblSearch);
            buttonPanel.Controls.Add(txtSearch);
            buttonPanel.Controls.Add(btnStages);
            buttonPanel.Controls.Add(btnStudents);
            buttonPanel.Controls.Add(btnSupervisedNIR);
            buttonPanel.Controls.Add(btnUploadWork);
            buttonPanel.Controls.Add(btnMyWorks);
            buttonPanel.Controls.Add(btnMyData);
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.Location = new Point(3, 170);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Size = new Size(976, 98);
            buttonPanel.TabIndex = 1;
            // 
            // btnCreateNIR
            // 
            btnCreateNIR.Location = new Point(531, 54);
            btnCreateNIR.Name = "btnCreateNIR";
            btnCreateNIR.Size = new Size(152, 29);
            btnCreateNIR.TabIndex = 9;
            btnCreateNIR.Text = "➕ Создать НИР";
            btnCreateNIR.UseVisualStyleBackColor = true;
            btnCreateNIR.Click += btnCreateNIR_Click;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(842, 66);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(125, 29);
            btnClearSearch.TabIndex = 8;
            btnClearSearch.Text = "✖ Очистить";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(606, 24);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(55, 20);
            lblSearch.TabIndex = 7;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(667, 21);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Поиск по названию, шифру...";
            txtSearch.Size = new Size(300, 27);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnStages
            // 
            btnStages.Location = new Point(363, 54);
            btnStages.Name = "btnStages";
            btnStages.Size = new Size(162, 29);
            btnStages.TabIndex = 5;
            btnStages.Text = "📈 Контроль этапов";
            btnStages.UseVisualStyleBackColor = true;
            btnStages.Click += btnStages_Click;
            // 
            // btnStudents
            // 
            btnStudents.Location = new Point(357, 19);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(123, 29);
            btnStudents.TabIndex = 4;
            btnStudents.Text = "👥 Cтуденты";
            btnStudents.UseVisualStyleBackColor = true;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnSupervisedNIR
            // 
            btnSupervisedNIR.Location = new Point(184, 54);
            btnSupervisedNIR.Name = "btnSupervisedNIR";
            btnSupervisedNIR.Size = new Size(173, 29);
            btnSupervisedNIR.TabIndex = 3;
            btnSupervisedNIR.Text = "📊 Руководимые НИР";
            btnSupervisedNIR.UseVisualStyleBackColor = true;
            btnSupervisedNIR.Click += btnSupervisedNIR_Click;
            // 
            // btnUploadWork
            // 
            btnUploadWork.Location = new Point(25, 54);
            btnUploadWork.Name = "btnUploadWork";
            btnUploadWork.Size = new Size(153, 29);
            btnUploadWork.TabIndex = 2;
            btnUploadWork.Text = "📤 Отчет";
            btnUploadWork.UseVisualStyleBackColor = true;
            btnUploadWork.Click += btnUploadWork_Click;
            // 
            // btnMyWorks
            // 
            btnMyWorks.Location = new Point(198, 19);
            btnMyWorks.Name = "btnMyWorks";
            btnMyWorks.Size = new Size(145, 29);
            btnMyWorks.TabIndex = 1;
            btnMyWorks.Text = "📚 Мои работы";
            btnMyWorks.UseVisualStyleBackColor = true;
            btnMyWorks.Click += btnMyWorks_Click;
            // 
            // btnMyData
            // 
            btnMyData.Location = new Point(26, 19);
            btnMyData.Name = "btnMyData";
            btnMyData.Size = new Size(153, 29);
            btnMyData.TabIndex = 0;
            btnMyData.Text = "👤 Мои данные";
            btnMyData.UseVisualStyleBackColor = true;
            btnMyData.Click += btnMyData_Click;
            // 
            // contentPanel
            // 
            contentPanel.AutoScroll = true;
            contentPanel.BackColor = Color.Tan;
            contentPanel.Controls.Add(dgvMyWorks);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(3, 274);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(976, 276);
            contentPanel.TabIndex = 2;
            // 
            // dgvMyWorks
            // 
            dgvMyWorks.AllowUserToAddRows = false;
            dgvMyWorks.BackgroundColor = Color.WhiteSmoke;
            dgvMyWorks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyWorks.Dock = DockStyle.Fill;
            dgvMyWorks.Location = new Point(0, 0);
            dgvMyWorks.Name = "dgvMyWorks";
            dgvMyWorks.ReadOnly = true;
            dgvMyWorks.RowHeadersWidth = 51;
            dgvMyWorks.Size = new Size(976, 276);
            dgvMyWorks.TabIndex = 0;
            dgvMyWorks.CellDoubleClick += dgvMyWorks_CellDoubleClick;
            // 
            // TeacherMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(982, 553);
            Controls.Add(mainPanel);
            Name = "TeacherMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Личный кабинет преподавателя";
            mainPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            gbStats.ResumeLayout(false);
            gbStats.PerformLayout();
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMyWorks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainPanel;
        private Panel headerPanel;
        private GroupBox gbStats;
        private Label lblOverdue;
        private Label lblCompleted;
        private Label lblInWork;
        private Label lblTotalNIR;
        private Label lblPosition;
        private Label lblDepartment;
        private Label lblTeacherName;
        private Panel buttonPanel;
        private Button btnStages;
        private Button btnStudents;
        private Button btnSupervisedNIR;
        private Button btnUploadWork;
        private Button btnMyWorks;
        private Button btnMyData;
        private Panel contentPanel;
        private DataGridView dgvMyWorks;
        private Button btnClearSearch;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnCreateNIR;
    }
}