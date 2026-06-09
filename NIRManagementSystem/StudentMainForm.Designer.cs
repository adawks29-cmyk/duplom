namespace NIRManagementSystem
{
    partial class StudentMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentMainForm));
            headerPanel = new Panel();
            btnClearSearch = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnMyWorks = new Button();
            btnMyData = new Button();
            gbStats = new GroupBox();
            lblCompleted = new Label();
            lblInWork = new Label();
            lblTotalNIR = new Label();
            lblDepartment = new Label();
            lblGroupNumber = new Label();
            lblStudentName = new Label();
            dgvMyWorks = new DataGridView();
            headerPanel.SuspendLayout();
            gbStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyWorks).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = SystemColors.HotTrack;
            headerPanel.BackgroundImage = (Image)resources.GetObject("headerPanel.BackgroundImage");
            headerPanel.Controls.Add(btnClearSearch);
            headerPanel.Controls.Add(lblSearch);
            headerPanel.Controls.Add(txtSearch);
            headerPanel.Controls.Add(btnMyWorks);
            headerPanel.Controls.Add(btnMyData);
            headerPanel.Controls.Add(gbStats);
            headerPanel.Controls.Add(lblDepartment);
            headerPanel.Controls.Add(lblGroupNumber);
            headerPanel.Controls.Add(lblStudentName);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(954, 193);
            headerPanel.TabIndex = 0;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(828, 158);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(114, 29);
            btnClearSearch.TabIndex = 5;
            btnClearSearch.Text = "✖ Очистить";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = SystemColors.ActiveCaption;
            lblSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSearch.ForeColor = SystemColors.ControlLight;
            lblSearch.Location = new Point(568, 130);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(68, 23);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(642, 126);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Поиск по названию, шифру...";
            txtSearch.Size = new Size(300, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnMyWorks
            // 
            btnMyWorks.BackColor = Color.SandyBrown;
            btnMyWorks.Location = new Point(170, 145);
            btnMyWorks.Name = "btnMyWorks";
            btnMyWorks.Size = new Size(150, 30);
            btnMyWorks.TabIndex = 2;
            btnMyWorks.Text = "📚 Мои работы";
            btnMyWorks.UseVisualStyleBackColor = false;
            btnMyWorks.Click += btnMyWorks_Click;
            // 
            // btnMyData
            // 
            btnMyData.BackColor = Color.Peru;
            btnMyData.Location = new Point(12, 145);
            btnMyData.Name = "btnMyData";
            btnMyData.Size = new Size(150, 30);
            btnMyData.TabIndex = 1;
            btnMyData.Text = "👤 Мои данные";
            btnMyData.UseVisualStyleBackColor = false;
            btnMyData.Click += btnMyData_Click;
            // 
            // gbStats
            // 
            gbStats.BackColor = SystemColors.MenuHighlight;
            gbStats.BackgroundImage = (Image)resources.GetObject("gbStats.BackgroundImage");
            gbStats.Controls.Add(lblCompleted);
            gbStats.Controls.Add(lblInWork);
            gbStats.Controls.Add(lblTotalNIR);
            gbStats.ForeColor = SystemColors.ControlLightLight;
            gbStats.Location = new Point(662, 20);
            gbStats.Name = "gbStats";
            gbStats.Size = new Size(280, 100);
            gbStats.TabIndex = 3;
            gbStats.TabStop = false;
            gbStats.Text = "📊 СТАТИСТИКА";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(150, 30);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(128, 20);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "✅ Завершено: 0";
            // 
            // lblInWork
            // 
            lblInWork.AutoSize = true;
            lblInWork.Location = new Point(20, 60);
            lblInWork.Name = "lblInWork";
            lblInWork.Size = new Size(111, 20);
            lblInWork.TabIndex = 1;
            lblInWork.Text = "⚙️ В работе: 0";
            // 
            // lblTotalNIR
            // 
            lblTotalNIR.AutoSize = true;
            lblTotalNIR.Location = new Point(20, 30);
            lblTotalNIR.Name = "lblTotalNIR";
            lblTotalNIR.Size = new Size(120, 20);
            lblTotalNIR.TabIndex = 0;
            lblTotalNIR.Text = "📚 Всего НИР: 0";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.BackColor = SystemColors.ActiveCaption;
            lblDepartment.Font = new Font("Segoe UI", 11F);
            lblDepartment.Location = new Point(25, 90);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(63, 25);
            lblDepartment.TabIndex = 2;
            lblDepartment.Text = "label1";
            // 
            // lblGroupNumber
            // 
            lblGroupNumber.AutoSize = true;
            lblGroupNumber.BackColor = SystemColors.ActiveCaption;
            lblGroupNumber.Font = new Font("Segoe UI", 11F);
            lblGroupNumber.Location = new Point(25, 60);
            lblGroupNumber.Name = "lblGroupNumber";
            lblGroupNumber.Size = new Size(63, 25);
            lblGroupNumber.TabIndex = 1;
            lblGroupNumber.Text = "label1";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.BackColor = SystemColors.ActiveCaption;
            lblStudentName.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblStudentName.Location = new Point(25, 20);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(96, 38);
            lblStudentName.TabIndex = 0;
            lblStudentName.Text = "label1";
            // 
            // dgvMyWorks
            // 
            dgvMyWorks.BackgroundColor = SystemColors.ActiveCaption;
            dgvMyWorks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyWorks.Dock = DockStyle.Fill;
            dgvMyWorks.Location = new Point(0, 193);
            dgvMyWorks.Name = "dgvMyWorks";
            dgvMyWorks.ReadOnly = true;
            dgvMyWorks.RowHeadersWidth = 51;
            dgvMyWorks.Size = new Size(954, 257);
            dgvMyWorks.TabIndex = 1;
            // 
            // StudentMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 450);
            Controls.Add(dgvMyWorks);
            Controls.Add(headerPanel);
            Name = "StudentMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentMainForm";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            gbStats.ResumeLayout(false);
            gbStats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyWorks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private GroupBox gbStats;
        private Label lblDepartment;
        private Label lblGroupNumber;
        private Label lblStudentName;
        private Button btnMyWorks;
        private Button btnMyData;
        private Label lblCompleted;
        private Label lblInWork;
        private Label lblTotalNIR;
        private DataGridView dgvMyWorks;
        private TextBox txtSearch;
        private Button btnClearSearch;
        private Label lblSearch;
    }
}