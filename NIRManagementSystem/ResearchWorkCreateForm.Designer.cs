namespace NIRManagementSystem
{
    partial class ResearchWorkCreateForm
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
            lblFormTitle = new Label();
            lblSubtitle = new Label();
            gbBasicInfo = new GroupBox();
            txtArticleLink = new TextBox();
            cmbStatus = new ComboBox();
            cmbDepartment = new ComboBox();
            txtDescription = new TextBox();
            cmbWorkType = new ComboBox();
            txtCipher = new TextBox();
            txtTitle = new TextBox();
            lblArticleLink = new Label();
            lblStatus = new Label();
            lblDepartment = new Label();
            lblDescription = new Label();
            lblWorkType = new Label();
            lblCipher = new Label();
            lblTitle = new Label();
            gbDates = new GroupBox();
            dtpActualEndDate = new DateTimePicker();
            dtpPlannedEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            lblActualEndDate = new Label();
            lblPlannedEndDate = new Label();
            lblStartDate = new Label();
            gbAuthor = new GroupBox();
            cmbSelectAuthor = new ComboBox();
            lblSelectAuthor = new Label();
            rbStudentAuthor = new RadioButton();
            rbTeacherAuthor = new RadioButton();
            gbParticipants = new GroupBox();
            dgvParticipants = new DataGridView();
            btnRemoveParticipant = new Button();
            btnAddParticipant = new Button();
            bottomPanel = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            headerPanel.SuspendLayout();
            gbBasicInfo.SuspendLayout();
            gbDates.SuspendLayout();
            gbAuthor.SuspendLayout();
            gbParticipants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).BeginInit();
            bottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = SystemColors.HotTrack;
            headerPanel.Controls.Add(lblFormTitle);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.ForeColor = SystemColors.ActiveCaptionText;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(4, 3, 4, 3);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(12, 11, 12, 11);
            headerPanel.Size = new Size(982, 82);
            headerPanel.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.Font = new Font("Sitka Small", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFormTitle.ForeColor = SystemColors.ButtonFace;
            lblFormTitle.Location = new Point(25, 48);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(500, 25);
            lblFormTitle.TabIndex = 1;
            lblFormTitle.Text = "Создание новой работы (НИР)";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Sitka Display", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSubtitle.ForeColor = SystemColors.ButtonFace;
            lblSubtitle.Location = new Point(16, 11);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(625, 35);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Руководитель: ...";
            // 
            // gbBasicInfo
            // 
            gbBasicInfo.Controls.Add(txtArticleLink);
            gbBasicInfo.Controls.Add(cmbStatus);
            gbBasicInfo.Controls.Add(cmbDepartment);
            gbBasicInfo.Controls.Add(txtDescription);
            gbBasicInfo.Controls.Add(cmbWorkType);
            gbBasicInfo.Controls.Add(txtCipher);
            gbBasicInfo.Controls.Add(txtTitle);
            gbBasicInfo.Controls.Add(lblArticleLink);
            gbBasicInfo.Controls.Add(lblStatus);
            gbBasicInfo.Controls.Add(lblDepartment);
            gbBasicInfo.Controls.Add(lblDescription);
            gbBasicInfo.Controls.Add(lblWorkType);
            gbBasicInfo.Controls.Add(lblCipher);
            gbBasicInfo.Controls.Add(lblTitle);
            gbBasicInfo.Location = new Point(13, 88);
            gbBasicInfo.Margin = new Padding(4, 3, 4, 3);
            gbBasicInfo.Name = "gbBasicInfo";
            gbBasicInfo.Padding = new Padding(4, 3, 4, 3);
            gbBasicInfo.Size = new Size(949, 275);
            gbBasicInfo.TabIndex = 1;
            gbBasicInfo.TabStop = false;
            gbBasicInfo.Text = "Основная информация";
            // 
            // txtArticleLink
            // 
            txtArticleLink.Location = new Point(672, 204);
            txtArticleLink.Margin = new Padding(4, 3, 4, 3);
            txtArticleLink.Name = "txtArticleLink";
            txtArticleLink.Size = new Size(258, 26);
            txtArticleLink.TabIndex = 13;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(572, 146);
            cmbStatus.Margin = new Padding(4, 3, 4, 3);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(356, 31);
            cmbStatus.TabIndex = 12;
            // 
            // cmbDepartment
            // 
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(594, 89);
            cmbDepartment.Margin = new Padding(4, 3, 4, 3);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(336, 31);
            cmbDepartment.TabIndex = 11;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(128, 199);
            txtDescription.Margin = new Padding(4, 3, 4, 3);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(359, 68);
            txtDescription.TabIndex = 10;
            // 
            // cmbWorkType
            // 
            cmbWorkType.FormattingEnabled = true;
            cmbWorkType.Items.AddRange(new object[] { "Статья", "Научный доклад", "Выступление на конференции", "Патент", "Монография", "Диссертация", "Рецензия", "Методические указания" });
            cmbWorkType.Location = new Point(144, 146);
            cmbWorkType.Margin = new Padding(4, 3, 4, 3);
            cmbWorkType.Name = "cmbWorkType";
            cmbWorkType.Size = new Size(344, 31);
            cmbWorkType.TabIndex = 9;
            // 
            // txtCipher
            // 
            txtCipher.Location = new Point(126, 89);
            txtCipher.Margin = new Padding(4, 3, 4, 3);
            txtCipher.Name = "txtCipher";
            txtCipher.Size = new Size(362, 26);
            txtCipher.TabIndex = 8;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(126, 31);
            txtTitle.Margin = new Padding(4, 3, 4, 3);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(586, 26);
            txtTitle.TabIndex = 7;
            // 
            // lblArticleLink
            // 
            lblArticleLink.AutoSize = true;
            lblArticleLink.Location = new Point(496, 207);
            lblArticleLink.Margin = new Padding(4, 0, 4, 0);
            lblArticleLink.Name = "lblArticleLink";
            lblArticleLink.Size = new Size(161, 23);
            lblArticleLink.TabIndex = 6;
            lblArticleLink.Text = "Ссылка на статью:";
            lblArticleLink.Click += lblArticleLink_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(496, 149);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(70, 23);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Статус:";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(496, 92);
            lblDepartment.Margin = new Padding(4, 0, 4, 0);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(85, 23);
            lblDepartment.TabIndex = 4;
            lblDepartment.Text = "Кафедра:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(18, 207);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(93, 23);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Описание:";
            // 
            // lblWorkType
            // 
            lblWorkType.AutoSize = true;
            lblWorkType.Location = new Point(18, 149);
            lblWorkType.Margin = new Padding(4, 0, 4, 0);
            lblWorkType.Name = "lblWorkType";
            lblWorkType.Size = new Size(109, 23);
            lblWorkType.TabIndex = 2;
            lblWorkType.Text = "Тип работы:";
            // 
            // lblCipher
            // 
            lblCipher.AutoSize = true;
            lblCipher.Location = new Point(18, 92);
            lblCipher.Margin = new Padding(4, 0, 4, 0);
            lblCipher.Name = "lblCipher";
            lblCipher.Size = new Size(64, 23);
            lblCipher.TabIndex = 1;
            lblCipher.Text = "Шифр:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(18, 35);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(92, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Название:";
            // 
            // gbDates
            // 
            gbDates.Controls.Add(dtpActualEndDate);
            gbDates.Controls.Add(dtpPlannedEndDate);
            gbDates.Controls.Add(dtpStartDate);
            gbDates.Controls.Add(lblActualEndDate);
            gbDates.Controls.Add(lblPlannedEndDate);
            gbDates.Controls.Add(lblStartDate);
            gbDates.Location = new Point(13, 370);
            gbDates.Margin = new Padding(4, 3, 4, 3);
            gbDates.Name = "gbDates";
            gbDates.Padding = new Padding(4, 3, 4, 3);
            gbDates.Size = new Size(461, 166);
            gbDates.TabIndex = 2;
            gbDates.TabStop = false;
            gbDates.Text = "Даты";
            // 
            // dtpActualEndDate
            // 
            dtpActualEndDate.Location = new Point(228, 128);
            dtpActualEndDate.Margin = new Padding(4, 3, 4, 3);
            dtpActualEndDate.Name = "dtpActualEndDate";
            dtpActualEndDate.Size = new Size(225, 26);
            dtpActualEndDate.TabIndex = 5;
            // 
            // dtpPlannedEndDate
            // 
            dtpPlannedEndDate.Location = new Point(228, 79);
            dtpPlannedEndDate.Margin = new Padding(4, 3, 4, 3);
            dtpPlannedEndDate.Name = "dtpPlannedEndDate";
            dtpPlannedEndDate.Size = new Size(225, 26);
            dtpPlannedEndDate.TabIndex = 4;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(150, 30);
            dtpStartDate.Margin = new Padding(4, 3, 4, 3);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(304, 26);
            dtpStartDate.TabIndex = 3;
            // 
            // lblActualEndDate
            // 
            lblActualEndDate.AutoSize = true;
            lblActualEndDate.Location = new Point(18, 133);
            lblActualEndDate.Margin = new Padding(4, 0, 4, 0);
            lblActualEndDate.Name = "lblActualEndDate";
            lblActualEndDate.Size = new Size(180, 23);
            lblActualEndDate.TabIndex = 2;
            lblActualEndDate.Text = "Реальное окончание:";
            // 
            // lblPlannedEndDate
            // 
            lblPlannedEndDate.AutoSize = true;
            lblPlannedEndDate.Location = new Point(18, 85);
            lblPlannedEndDate.Margin = new Padding(4, 0, 4, 0);
            lblPlannedEndDate.Name = "lblPlannedEndDate";
            lblPlannedEndDate.Size = new Size(183, 23);
            lblPlannedEndDate.TabIndex = 1;
            lblPlannedEndDate.Text = "Плановое окончание:";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(22, 36);
            lblStartDate.Margin = new Padding(4, 0, 4, 0);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(117, 23);
            lblStartDate.TabIndex = 0;
            lblStartDate.Text = "Дата начала:";
            // 
            // gbAuthor
            // 
            gbAuthor.Controls.Add(cmbSelectAuthor);
            gbAuthor.Controls.Add(lblSelectAuthor);
            gbAuthor.Controls.Add(rbStudentAuthor);
            gbAuthor.Controls.Add(rbTeacherAuthor);
            gbAuthor.Location = new Point(482, 370);
            gbAuthor.Margin = new Padding(4, 3, 4, 3);
            gbAuthor.Name = "gbAuthor";
            gbAuthor.Padding = new Padding(4, 3, 4, 3);
            gbAuthor.Size = new Size(482, 166);
            gbAuthor.TabIndex = 3;
            gbAuthor.TabStop = false;
            gbAuthor.Text = "Авторство";
            // 
            // cmbSelectAuthor
            // 
            cmbSelectAuthor.FormattingEnabled = true;
            cmbSelectAuthor.Location = new Point(162, 122);
            cmbSelectAuthor.Margin = new Padding(4, 3, 4, 3);
            cmbSelectAuthor.Name = "cmbSelectAuthor";
            cmbSelectAuthor.Size = new Size(286, 31);
            cmbSelectAuthor.TabIndex = 3;
            // 
            // lblSelectAuthor
            // 
            lblSelectAuthor.AutoSize = true;
            lblSelectAuthor.Location = new Point(15, 125);
            lblSelectAuthor.Margin = new Padding(4, 0, 4, 0);
            lblSelectAuthor.Name = "lblSelectAuthor";
            lblSelectAuthor.Size = new Size(125, 23);
            lblSelectAuthor.TabIndex = 2;
            lblSelectAuthor.Text = "Выбор автора:";
            // 
            // rbStudentAuthor
            // 
            rbStudentAuthor.AutoSize = true;
            rbStudentAuthor.Location = new Point(28, 79);
            rbStudentAuthor.Margin = new Padding(4, 3, 4, 3);
            rbStudentAuthor.Name = "rbStudentAuthor";
            rbStudentAuthor.Size = new Size(159, 27);
            rbStudentAuthor.TabIndex = 1;
            rbStudentAuthor.TabStop = true;
            rbStudentAuthor.Text = "Автор - Студент";
            rbStudentAuthor.UseVisualStyleBackColor = true;
            rbStudentAuthor.CheckedChanged += rbStudentAuthor_CheckedChanged;
            // 
            // rbTeacherAuthor
            // 
            rbTeacherAuthor.AutoSize = true;
            rbTeacherAuthor.Location = new Point(28, 31);
            rbTeacherAuthor.Margin = new Padding(4, 3, 4, 3);
            rbTeacherAuthor.Name = "rbTeacherAuthor";
            rbTeacherAuthor.Size = new Size(216, 27);
            rbTeacherAuthor.TabIndex = 0;
            rbTeacherAuthor.TabStop = true;
            rbTeacherAuthor.Text = "Автор - Преподаватель";
            rbTeacherAuthor.UseVisualStyleBackColor = true;
            rbTeacherAuthor.CheckedChanged += rbTeacherAuthor_CheckedChanged;
            // 
            // gbParticipants
            // 
            gbParticipants.Controls.Add(dgvParticipants);
            gbParticipants.Controls.Add(btnRemoveParticipant);
            gbParticipants.Controls.Add(btnAddParticipant);
            gbParticipants.Location = new Point(16, 542);
            gbParticipants.Name = "gbParticipants";
            gbParticipants.Size = new Size(948, 175);
            gbParticipants.TabIndex = 4;
            gbParticipants.TabStop = false;
            gbParticipants.Text = "Участники";
            // 
            // dgvParticipants
            // 
            dgvParticipants.AllowUserToAddRows = false;
            dgvParticipants.AllowUserToDeleteRows = false;
            dgvParticipants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParticipants.Location = new Point(184, 24);
            dgvParticipants.Name = "dgvParticipants";
            dgvParticipants.ReadOnly = true;
            dgvParticipants.RowHeadersWidth = 51;
            dgvParticipants.Size = new Size(730, 145);
            dgvParticipants.TabIndex = 2;
            dgvParticipants.SelectionChanged += dgvParticipants_SelectionChanged;
            // 
            // btnRemoveParticipant
            // 
            btnRemoveParticipant.Enabled = false;
            btnRemoveParticipant.Location = new Point(23, 73);
            btnRemoveParticipant.Name = "btnRemoveParticipant";
            btnRemoveParticipant.Size = new Size(127, 33);
            btnRemoveParticipant.TabIndex = 1;
            btnRemoveParticipant.Text = "❌ Удалить";
            btnRemoveParticipant.UseVisualStyleBackColor = true;
            btnRemoveParticipant.Click += btnRemoveParticipant_Click;
            // 
            // btnAddParticipant
            // 
            btnAddParticipant.Location = new Point(23, 32);
            btnAddParticipant.Name = "btnAddParticipant";
            btnAddParticipant.Size = new Size(127, 35);
            btnAddParticipant.TabIndex = 0;
            btnAddParticipant.Text = "➕ Добавить";
            btnAddParticipant.UseVisualStyleBackColor = true;
            btnAddParticipant.Click += btnAddParticipant_Click;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = SystemColors.ButtonShadow;
            bottomPanel.Controls.Add(btnCancel);
            bottomPanel.Controls.Add(btnSave);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 728);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(982, 78);
            bottomPanel.TabIndex = 5;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(172, 18);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(142, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "✕ Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(25, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(141, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ResearchWorkCreateForm
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 806);
            Controls.Add(bottomPanel);
            Controls.Add(gbParticipants);
            Controls.Add(gbAuthor);
            Controls.Add(gbDates);
            Controls.Add(gbBasicInfo);
            Controls.Add(headerPanel);
            Font = new Font("Sitka Small", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResearchWorkCreateForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Создание новой работы (НИР)";
            headerPanel.ResumeLayout(false);
            gbBasicInfo.ResumeLayout(false);
            gbBasicInfo.PerformLayout();
            gbDates.ResumeLayout(false);
            gbDates.PerformLayout();
            gbAuthor.ResumeLayout(false);
            gbAuthor.PerformLayout();
            gbParticipants.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).EndInit();
            bottomPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label lblSubtitle;
        private GroupBox gbBasicInfo;
        private Label lblTitle;
        private Label lblWorkType;
        private Label lblCipher;
        private Label lblDepartment;
        private Label lblDescription;
        private Label lblArticleLink;
        private Label lblStatus;
        private ComboBox cmbWorkType;
        private TextBox txtCipher;
        private TextBox txtTitle;
        private TextBox txtArticleLink;
        private ComboBox cmbStatus;
        private ComboBox cmbDepartment;
        private TextBox txtDescription;
        private GroupBox gbDates;
        private DateTimePicker dtpActualEndDate;
        private DateTimePicker dtpPlannedEndDate;
        private DateTimePicker dtpStartDate;
        private Label lblActualEndDate;
        private Label lblPlannedEndDate;
        private Label lblStartDate;
        private GroupBox gbAuthor;
        private Label lblSelectAuthor;
        private RadioButton rbStudentAuthor;
        private RadioButton rbTeacherAuthor;
        private ComboBox cmbSelectAuthor;
        private GroupBox gbParticipants;
        private Button btnRemoveParticipant;
        private Button btnAddParticipant;
        private DataGridView dgvParticipants;
        private Panel bottomPanel;
        private Button btnCancel;
        private Button btnSave;
        private Label lblFormTitle;
    }
}