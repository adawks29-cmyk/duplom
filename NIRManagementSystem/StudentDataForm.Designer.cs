namespace NIRManagementSystem
{
    partial class StudentDataForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentDataForm));
            pnlInfo = new Panel();
            lblRoleValue = new Label();
            lblRoleLabel = new Label();
            lblDepartmentValue = new Label();
            lblDepartmentLabel = new Label();
            lblGroupValue = new Label();
            lblGroupLabel = new Label();
            lblFullNameValue = new Label();
            lblFullNameLabel = new Label();
            gbEditableData = new GroupBox();
            txtNewPassword = new TextBox();
            txtLogin = new TextBox();
            txtEmail = new TextBox();
            lblPasswordLabel = new Label();
            lblLoginLabel = new Label();
            lblEmailLabel = new Label();
            txtPhone = new TextBox();
            lblPhoneLabel = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            pnlInfo.SuspendLayout();
            gbEditableData.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlInfo
            // 
            pnlInfo.BackgroundImage = (Image)resources.GetObject("pnlInfo.BackgroundImage");
            pnlInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlInfo.Controls.Add(lblRoleValue);
            pnlInfo.Controls.Add(lblRoleLabel);
            pnlInfo.Controls.Add(lblDepartmentValue);
            pnlInfo.Controls.Add(lblDepartmentLabel);
            pnlInfo.Controls.Add(lblGroupValue);
            pnlInfo.Controls.Add(lblGroupLabel);
            pnlInfo.Controls.Add(lblFullNameValue);
            pnlInfo.Controls.Add(lblFullNameLabel);
            pnlInfo.Dock = DockStyle.Top;
            pnlInfo.Location = new Point(0, 0);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(582, 160);
            pnlInfo.TabIndex = 0;
            // 
            // lblRoleValue
            // 
            lblRoleValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRoleValue.Location = new Point(103, 114);
            lblRoleValue.Name = "lblRoleValue";
            lblRoleValue.Size = new Size(400, 20);
            lblRoleValue.TabIndex = 7;
            lblRoleValue.Text = "label1";
            // 
            // lblRoleLabel
            // 
            lblRoleLabel.AutoSize = true;
            lblRoleLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRoleLabel.Location = new Point(38, 110);
            lblRoleLabel.Name = "lblRoleLabel";
            lblRoleLabel.Size = new Size(59, 25);
            lblRoleLabel.TabIndex = 6;
            lblRoleLabel.Text = "Роль:";
            // 
            // lblDepartmentValue
            // 
            lblDepartmentValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDepartmentValue.Location = new Point(103, 84);
            lblDepartmentValue.Name = "lblDepartmentValue";
            lblDepartmentValue.Size = new Size(400, 20);
            lblDepartmentValue.TabIndex = 5;
            lblDepartmentValue.Text = "label1";
            // 
            // lblDepartmentLabel
            // 
            lblDepartmentLabel.AutoSize = true;
            lblDepartmentLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDepartmentLabel.Location = new Point(2, 80);
            lblDepartmentLabel.Name = "lblDepartmentLabel";
            lblDepartmentLabel.Size = new Size(95, 25);
            lblDepartmentLabel.TabIndex = 4;
            lblDepartmentLabel.Text = "Кафедра:";
            // 
            // lblGroupValue
            // 
            lblGroupValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGroupValue.Location = new Point(104, 55);
            lblGroupValue.Name = "lblGroupValue";
            lblGroupValue.Size = new Size(400, 20);
            lblGroupValue.TabIndex = 3;
            lblGroupValue.Text = "label1";
            // 
            // lblGroupLabel
            // 
            lblGroupLabel.AutoSize = true;
            lblGroupLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGroupLabel.Location = new Point(20, 50);
            lblGroupLabel.Name = "lblGroupLabel";
            lblGroupLabel.Size = new Size(78, 25);
            lblGroupLabel.TabIndex = 2;
            lblGroupLabel.Text = "Группа:";
            // 
            // lblFullNameValue
            // 
            lblFullNameValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullNameValue.Location = new Point(104, 24);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.Size = new Size(400, 20);
            lblFullNameValue.TabIndex = 1;
            lblFullNameValue.Text = "label1";
            // 
            // lblFullNameLabel
            // 
            lblFullNameLabel.AutoSize = true;
            lblFullNameLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFullNameLabel.Location = new Point(40, 20);
            lblFullNameLabel.Name = "lblFullNameLabel";
            lblFullNameLabel.Size = new Size(60, 25);
            lblFullNameLabel.TabIndex = 0;
            lblFullNameLabel.Text = "ФИО:";
            // 
            // gbEditableData
            // 
            gbEditableData.BackgroundImage = (Image)resources.GetObject("gbEditableData.BackgroundImage");
            gbEditableData.Controls.Add(txtNewPassword);
            gbEditableData.Controls.Add(txtLogin);
            gbEditableData.Controls.Add(txtEmail);
            gbEditableData.Controls.Add(lblPasswordLabel);
            gbEditableData.Controls.Add(lblLoginLabel);
            gbEditableData.Controls.Add(lblEmailLabel);
            gbEditableData.Controls.Add(txtPhone);
            gbEditableData.Controls.Add(lblPhoneLabel);
            gbEditableData.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gbEditableData.Location = new Point(4, 166);
            gbEditableData.Name = "gbEditableData";
            gbEditableData.Size = new Size(578, 180);
            gbEditableData.TabIndex = 1;
            gbEditableData.TabStop = false;
            gbEditableData.Text = "Отредактировать свои данные";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Font = new Font("Segoe UI", 10.2F);
            txtNewPassword.Location = new Point(173, 135);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(393, 30);
            txtNewPassword.TabIndex = 7;
            // 
            // txtLogin
            // 
            txtLogin.Font = new Font("Segoe UI", 10.2F);
            txtLogin.Location = new Point(120, 99);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(446, 30);
            txtLogin.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10.2F);
            txtEmail.Location = new Point(120, 64);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(446, 30);
            txtEmail.TabIndex = 5;
            // 
            // lblPasswordLabel
            // 
            lblPasswordLabel.AutoSize = true;
            lblPasswordLabel.Location = new Point(20, 135);
            lblPasswordLabel.Name = "lblPasswordLabel";
            lblPasswordLabel.Size = new Size(147, 25);
            lblPasswordLabel.TabIndex = 4;
            lblPasswordLabel.Text = "Новый пароль:";
            // 
            // lblLoginLabel
            // 
            lblLoginLabel.AutoSize = true;
            lblLoginLabel.Location = new Point(20, 100);
            lblLoginLabel.Name = "lblLoginLabel";
            lblLoginLabel.Size = new Size(70, 25);
            lblLoginLabel.TabIndex = 3;
            lblLoginLabel.Text = "Логин:";
            // 
            // lblEmailLabel
            // 
            lblEmailLabel.AutoSize = true;
            lblEmailLabel.Location = new Point(20, 65);
            lblEmailLabel.Name = "lblEmailLabel";
            lblEmailLabel.Size = new Size(63, 25);
            lblEmailLabel.TabIndex = 2;
            lblEmailLabel.Text = "Email:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10.2F);
            txtPhone.Location = new Point(120, 30);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(446, 30);
            txtPhone.TabIndex = 1;
            // 
            // lblPhoneLabel
            // 
            lblPhoneLabel.AutoSize = true;
            lblPhoneLabel.Location = new Point(20, 30);
            lblPhoneLabel.Name = "lblPhoneLabel";
            lblPhoneLabel.Size = new Size(94, 25);
            lblPhoneLabel.TabIndex = 0;
            lblPhoneLabel.Text = "Телефон:";
            // 
            // pnlButtons
            // 
            pnlButtons.BackgroundImage = (Image)resources.GetObject("pnlButtons.BackgroundImage");
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 351);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(582, 57);
            pnlButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.GrayText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancel.Location = new Point(430, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "✖ Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.YellowGreen;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSave.Location = new Point(284, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(136, 35);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // StudentDataForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(582, 408);
            Controls.Add(pnlButtons);
            Controls.Add(gbEditableData);
            Controls.Add(pnlInfo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentDataForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Мои данные";
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            gbEditableData.ResumeLayout(false);
            gbEditableData.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlInfo;
        private Label lblFullNameValue;
        private Label lblFullNameLabel;
        private Label lblRoleValue;
        private Label lblRoleLabel;
        private Label lblDepartmentValue;
        private Label lblDepartmentLabel;
        private Label lblGroupValue;
        private Label lblGroupLabel;
        private GroupBox gbEditableData;
        private Label lblPasswordLabel;
        private Label lblLoginLabel;
        private Label lblEmailLabel;
        private TextBox txtPhone;
        private Label lblPhoneLabel;
        private TextBox txtNewPassword;
        private TextBox txtLogin;
        private TextBox txtEmail;
        private Panel pnlButtons;
        private Button btnCancel;
        private Button btnSave;
    }
}