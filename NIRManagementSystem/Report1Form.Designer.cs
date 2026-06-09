namespace NIRManagementSystem
{
    partial class Report1Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Report1Form));
            lblSelectWork = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            cmbResearchWorks = new ComboBox();
            lblEvent = new Label();
            txtEventName = new TextBox();
            lblArticleLink = new Label();
            txtArticleLink = new TextBox();
            lblParticipants = new Label();
            dgvParticipants = new DataGridView();
            btnCreateReport = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).BeginInit();
            SuspendLayout();
            // 
            // lblSelectWork
            // 
            lblSelectWork.AutoSize = true;
            lblSelectWork.Location = new Point(20, 20);
            lblSelectWork.Name = "lblSelectWork";
            lblSelectWork.Size = new Size(212, 20);
            lblSelectWork.TabIndex = 0;
            lblSelectWork.Text = "1. Выберите научную работу:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 50);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(55, 20);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(81, 47);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(347, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbResearchWorks
            // 
            cmbResearchWorks.FormattingEnabled = true;
            cmbResearchWorks.Location = new Point(81, 80);
            cmbResearchWorks.Name = "cmbResearchWorks";
            cmbResearchWorks.Size = new Size(347, 28);
            cmbResearchWorks.TabIndex = 3;
            cmbResearchWorks.SelectedIndexChanged += cmbResearchWorks_SelectedIndexChanged;
            // 
            // lblEvent
            // 
            lblEvent.AutoSize = true;
            lblEvent.Location = new Point(20, 130);
            lblEvent.Name = "lblEvent";
            lblEvent.Size = new Size(194, 20);
            lblEvent.TabIndex = 4;
            lblEvent.Text = "2. Название мероприятия:";
            // 
            // txtEventName
            // 
            txtEventName.Location = new Point(220, 127);
            txtEventName.Multiline = true;
            txtEventName.Name = "txtEventName";
            txtEventName.Size = new Size(354, 73);
            txtEventName.TabIndex = 5;
            // 
            // lblArticleLink
            // 
            lblArticleLink.AutoSize = true;
            lblArticleLink.Location = new Point(20, 210);
            lblArticleLink.Name = "lblArticleLink";
            lblArticleLink.Size = new Size(244, 20);
            lblArticleLink.TabIndex = 6;
            lblArticleLink.Text = "3. eLIBRARY ID (ссылка на статью):";
            // 
            // txtArticleLink
            // 
            txtArticleLink.Location = new Point(261, 207);
            txtArticleLink.Name = "txtArticleLink";
            txtArticleLink.Size = new Size(313, 27);
            txtArticleLink.TabIndex = 7;
            // 
            // lblParticipants
            // 
            lblParticipants.AutoSize = true;
            lblParticipants.Location = new Point(20, 260);
            lblParticipants.Name = "lblParticipants";
            lblParticipants.Size = new Size(201, 20);
            lblParticipants.TabIndex = 8;
            lblParticipants.Text = "4. Участники исследования:";
            // 
            // dgvParticipants
            // 
            dgvParticipants.BackgroundColor = Color.SteelBlue;
            dgvParticipants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParticipants.Location = new Point(20, 290);
            dgvParticipants.Name = "dgvParticipants";
            dgvParticipants.RowHeadersWidth = 51;
            dgvParticipants.Size = new Size(550, 150);
            dgvParticipants.TabIndex = 9;
            // 
            // btnCreateReport
            // 
            btnCreateReport.Location = new Point(26, 473);
            btnCreateReport.Name = "btnCreateReport";
            btnCreateReport.Size = new Size(195, 52);
            btnCreateReport.TabIndex = 10;
            btnCreateReport.Text = "Создать служебную записку";
            btnCreateReport.UseVisualStyleBackColor = true;
            btnCreateReport.Click += btnCreateReport_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(480, 496);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // Report1Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(585, 537);
            Controls.Add(btnCancel);
            Controls.Add(btnCreateReport);
            Controls.Add(dgvParticipants);
            Controls.Add(lblParticipants);
            Controls.Add(txtArticleLink);
            Controls.Add(lblArticleLink);
            Controls.Add(txtEventName);
            Controls.Add(lblEvent);
            Controls.Add(cmbResearchWorks);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblSelectWork);
            Name = "Report1Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report1Form";
            Load += Report1Form_Load;
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSelectWork;
        private Label lblSearch;
        private TextBox txtSearch;
        private ComboBox cmbResearchWorks;
        private Label lblEvent;
        private TextBox txtEventName;
        private Label lblArticleLink;
        private TextBox txtArticleLink;
        private Label lblParticipants;
        private DataGridView dgvParticipants;
        private Button btnCreateReport;
        private Button btnCancel;
    }
}