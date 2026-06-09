namespace NIRManagementSystem
{
    partial class ResearchWorkEditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResearchWorkEditForm));
            headerPanel = new Panel();
            lblSupervisor = new Label();
            lblStatus = new Label();
            lblDepartment = new Label();
            lblTitle = new Label();
            gbMainInfo = new GroupBox();
            txtWorkType = new TextBox();
            lblWorkTypeLabel = new Label();
            txtArticleLink = new TextBox();
            lblArticleLinkLabel = new Label();
            cmbStatus = new ComboBox();
            lblStatusLabel = new Label();
            txtDescription = new TextBox();
            lblDescriptionLabel = new Label();
            txtCipher = new TextBox();
            lblCipherLabel = new Label();
            txtTitle = new TextBox();
            lblTitleLabel = new Label();
            gbDates = new GroupBox();
            dtpActualEndDate = new DateTimePicker();
            lblActualEndLabel = new Label();
            dtpPlannedEndDate = new DateTimePicker();
            lblPlannedEndLabel = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDateLabel = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            headerPanel.SuspendLayout();
            gbMainInfo.SuspendLayout();
            gbDates.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = SystemColors.HotTrack;
            headerPanel.Controls.Add(lblSupervisor);
            headerPanel.Controls.Add(lblStatus);
            headerPanel.Controls.Add(lblDepartment);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(10);
            headerPanel.Size = new Size(782, 120);
            headerPanel.TabIndex = 0;
            // 
            // lblSupervisor
            // 
            lblSupervisor.Font = new Font("Segoe UI", 10.2F);
            lblSupervisor.Location = new Point(500, 50);
            lblSupervisor.Name = "lblSupervisor";
            lblSupervisor.Size = new Size(270, 60);
            lblSupervisor.TabIndex = 3;
            lblSupervisor.Text = "label1";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 10.2F);
            lblStatus.Location = new Point(316, 50);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(164, 60);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "label1";
            // 
            // lblDepartment
            // 
            lblDepartment.Font = new Font("Segoe UI", 10.2F);
            lblDepartment.Location = new Point(20, 50);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(290, 60);
            lblDepartment.TabIndex = 1;
            lblDepartment.Text = "label1";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(750, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "label1";
            // 
            // gbMainInfo
            // 
            gbMainInfo.BackgroundImage = (Image)resources.GetObject("gbMainInfo.BackgroundImage");
            gbMainInfo.Controls.Add(txtWorkType);
            gbMainInfo.Controls.Add(lblWorkTypeLabel);
            gbMainInfo.Controls.Add(txtArticleLink);
            gbMainInfo.Controls.Add(lblArticleLinkLabel);
            gbMainInfo.Controls.Add(cmbStatus);
            gbMainInfo.Controls.Add(lblStatusLabel);
            gbMainInfo.Controls.Add(txtDescription);
            gbMainInfo.Controls.Add(lblDescriptionLabel);
            gbMainInfo.Controls.Add(txtCipher);
            gbMainInfo.Controls.Add(lblCipherLabel);
            gbMainInfo.Controls.Add(txtTitle);
            gbMainInfo.Controls.Add(lblTitleLabel);
            gbMainInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gbMainInfo.Location = new Point(20, 130);
            gbMainInfo.Name = "gbMainInfo";
            gbMainInfo.Padding = new Padding(10);
            gbMainInfo.Size = new Size(750, 313);
            gbMainInfo.TabIndex = 1;
            gbMainInfo.TabStop = false;
            gbMainInfo.Text = "📝 Основная информация";
            // 
            // txtWorkType
            // 
            txtWorkType.Location = new Point(180, 282);
            txtWorkType.Name = "txtWorkType";
            txtWorkType.Size = new Size(300, 30);
            txtWorkType.TabIndex = 11;
            // 
            // lblWorkTypeLabel
            // 
            lblWorkTypeLabel.AutoSize = true;
            lblWorkTypeLabel.Font = new Font("Segoe UI", 10.2F);
            lblWorkTypeLabel.Location = new Point(20, 285);
            lblWorkTypeLabel.Name = "lblWorkTypeLabel";
            lblWorkTypeLabel.Size = new Size(106, 23);
            lblWorkTypeLabel.TabIndex = 10;
            lblWorkTypeLabel.Text = "Тип работы:";
            // 
            // txtArticleLink
            // 
            txtArticleLink.Location = new Point(180, 247);
            txtArticleLink.Name = "txtArticleLink";
            txtArticleLink.Size = new Size(520, 30);
            txtArticleLink.TabIndex = 9;
            // 
            // lblArticleLinkLabel
            // 
            lblArticleLinkLabel.AutoSize = true;
            lblArticleLinkLabel.Font = new Font("Segoe UI", 10.2F);
            lblArticleLinkLabel.Location = new Point(20, 250);
            lblArticleLinkLabel.Name = "lblArticleLinkLabel";
            lblArticleLinkLabel.Size = new Size(154, 23);
            lblArticleLinkLabel.TabIndex = 8;
            lblArticleLinkLabel.Text = "Ссылка на статью:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(94, 212);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(250, 31);
            cmbStatus.TabIndex = 7;
            // 
            // lblStatusLabel
            // 
            lblStatusLabel.AutoSize = true;
            lblStatusLabel.Font = new Font("Segoe UI", 10.2F);
            lblStatusLabel.Location = new Point(20, 215);
            lblStatusLabel.Name = "lblStatusLabel";
            lblStatusLabel.Size = new Size(64, 23);
            lblStatusLabel.TabIndex = 6;
            lblStatusLabel.Text = "Статус:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(20, 125);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(680, 80);
            txtDescription.TabIndex = 5;
            // 
            // lblDescriptionLabel
            // 
            lblDescriptionLabel.AutoSize = true;
            lblDescriptionLabel.Font = new Font("Segoe UI", 10.2F);
            lblDescriptionLabel.Location = new Point(20, 100);
            lblDescriptionLabel.Name = "lblDescriptionLabel";
            lblDescriptionLabel.Size = new Size(93, 23);
            lblDescriptionLabel.TabIndex = 4;
            lblDescriptionLabel.Text = "Описание:";
            // 
            // txtCipher
            // 
            txtCipher.Location = new Point(180, 62);
            txtCipher.Name = "txtCipher";
            txtCipher.Size = new Size(200, 30);
            txtCipher.TabIndex = 3;
            // 
            // lblCipherLabel
            // 
            lblCipherLabel.AutoSize = true;
            lblCipherLabel.Font = new Font("Segoe UI", 10.2F);
            lblCipherLabel.Location = new Point(20, 65);
            lblCipherLabel.Name = "lblCipherLabel";
            lblCipherLabel.Size = new Size(62, 23);
            lblCipherLabel.TabIndex = 2;
            lblCipherLabel.Text = "Шифр:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(180, 27);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(520, 30);
            txtTitle.TabIndex = 1;
            // 
            // lblTitleLabel
            // 
            lblTitleLabel.AutoSize = true;
            lblTitleLabel.Font = new Font("Segoe UI", 10.2F);
            lblTitleLabel.Location = new Point(20, 30);
            lblTitleLabel.Name = "lblTitleLabel";
            lblTitleLabel.Size = new Size(153, 23);
            lblTitleLabel.TabIndex = 0;
            lblTitleLabel.Text = "Название работы:";
            // 
            // gbDates
            // 
            gbDates.BackgroundImage = (Image)resources.GetObject("gbDates.BackgroundImage");
            gbDates.Controls.Add(dtpActualEndDate);
            gbDates.Controls.Add(lblActualEndLabel);
            gbDates.Controls.Add(dtpPlannedEndDate);
            gbDates.Controls.Add(lblPlannedEndLabel);
            gbDates.Controls.Add(dtpStartDate);
            gbDates.Controls.Add(lblStartDateLabel);
            gbDates.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gbDates.Location = new Point(20, 449);
            gbDates.Name = "gbDates";
            gbDates.Size = new Size(750, 111);
            gbDates.TabIndex = 2;
            gbDates.TabStop = false;
            gbDates.Text = "📅 Временные рамки";
            // 
            // dtpActualEndDate
            // 
            dtpActualEndDate.Font = new Font("Segoe UI Semibold", 9F);
            dtpActualEndDate.Location = new Point(206, 67);
            dtpActualEndDate.Name = "dtpActualEndDate";
            dtpActualEndDate.ShowCheckBox = true;
            dtpActualEndDate.Size = new Size(200, 27);
            dtpActualEndDate.TabIndex = 5;
            // 
            // lblActualEndLabel
            // 
            lblActualEndLabel.AutoSize = true;
            lblActualEndLabel.Font = new Font("Segoe UI", 10.2F);
            lblActualEndLabel.Location = new Point(20, 70);
            lblActualEndLabel.Name = "lblActualEndLabel";
            lblActualEndLabel.Size = new Size(180, 23);
            lblActualEndLabel.TabIndex = 4;
            lblActualEndLabel.Text = "Реальное окончание:";
            // 
            // dtpPlannedEndDate
            // 
            dtpPlannedEndDate.Font = new Font("Segoe UI Semibold", 9F);
            dtpPlannedEndDate.Location = new Point(532, 27);
            dtpPlannedEndDate.Name = "dtpPlannedEndDate";
            dtpPlannedEndDate.Size = new Size(200, 27);
            dtpPlannedEndDate.TabIndex = 3;
            // 
            // lblPlannedEndLabel
            // 
            lblPlannedEndLabel.AutoSize = true;
            lblPlannedEndLabel.Font = new Font("Segoe UI", 10.2F);
            lblPlannedEndLabel.Location = new Point(343, 27);
            lblPlannedEndLabel.Name = "lblPlannedEndLabel";
            lblPlannedEndLabel.Size = new Size(183, 23);
            lblPlannedEndLabel.TabIndex = 2;
            lblPlannedEndLabel.Text = "Плановое окончание:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Font = new Font("Segoe UI Semibold", 9F);
            dtpStartDate.Location = new Point(137, 27);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(200, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // lblStartDateLabel
            // 
            lblStartDateLabel.AutoSize = true;
            lblStartDateLabel.Font = new Font("Segoe UI", 10.2F);
            lblStartDateLabel.Location = new Point(20, 30);
            lblStartDateLabel.Name = "lblStartDateLabel";
            lblStartDateLabel.Size = new Size(112, 23);
            lblStartDateLabel.TabIndex = 0;
            lblStartDateLabel.Text = "Дата начала:";
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = SystemColors.ScrollBar;
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 561);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(782, 48);
            pnlButtons.TabIndex = 3;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(139, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(119, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "✖ Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(16, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(117, 29);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ResearchWorkEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(782, 609);
            Controls.Add(pnlButtons);
            Controls.Add(gbDates);
            Controls.Add(gbMainInfo);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResearchWorkEditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Редактирование НИР";
            headerPanel.ResumeLayout(false);
            gbMainInfo.ResumeLayout(false);
            gbMainInfo.PerformLayout();
            gbDates.ResumeLayout(false);
            gbDates.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label lblStatus;
        private Label lblDepartment;
        private Label lblTitle;
        private Label lblSupervisor;
        private GroupBox gbMainInfo;
        private Label lblTitleLabel;
        private TextBox txtDescription;
        private Label lblDescriptionLabel;
        private TextBox txtCipher;
        private Label lblCipherLabel;
        private TextBox txtTitle;
        private GroupBox gbDates;
        private DateTimePicker dtpStartDate;
        private Label lblStartDateLabel;
        private DateTimePicker dtpActualEndDate;
        private Label lblActualEndLabel;
        private DateTimePicker dtpPlannedEndDate;
        private Label lblPlannedEndLabel;
        private Panel pnlButtons;
        private TextBox txtWorkType;
        private Label lblWorkTypeLabel;
        private TextBox txtArticleLink;
        private Label lblArticleLinkLabel;
        private ComboBox cmbStatus;
        private Label lblStatusLabel;
        private Button btnSave;
        private Button btnCancel;
    }
}