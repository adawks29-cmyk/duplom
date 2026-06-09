namespace NIRManagementSystem
{
    partial class TeacherDataForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TeacherDataForm));
            pnlInfo = new Panel();
            lblRoleValue = new Label();
            lblPositionValue = new Label();
            lblDepartmentValue = new Label();
            lblFullNameValue = new Label();
            gbEditableData = new GroupBox();
            txtElibraryLink = new TextBox();
            linkElibraryLink = new LinkLabel();
            label5 = new Label();
            txtNewPassword = new TextBox();
            label4 = new Label();
            txtLogin = new TextBox();
            label3 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            txtPhone = new TextBox();
            label1 = new Label();
            pnlButtons = new Panel();
            btnEditElibrary = new Button();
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
            pnlInfo.Controls.Add(lblPositionValue);
            pnlInfo.Controls.Add(lblDepartmentValue);
            pnlInfo.Controls.Add(lblFullNameValue);
            pnlInfo.Font = new Font("Microsoft Sans Serif", 10.2F);
            pnlInfo.Location = new Point(2, 2);
            pnlInfo.Margin = new Padding(4, 3, 4, 3);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(722, 139);
            pnlInfo.TabIndex = 0;
            // 
            // lblRoleValue
            // 
            lblRoleValue.AutoSize = true;
            lblRoleValue.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblRoleValue.Location = new Point(25, 110);
            lblRoleValue.Margin = new Padding(4, 0, 4, 0);
            lblRoleValue.Name = "lblRoleValue";
            lblRoleValue.Size = new Size(53, 20);
            lblRoleValue.TabIndex = 3;
            lblRoleValue.Text = "label1";
            // 
            // lblPositionValue
            // 
            lblPositionValue.AutoSize = true;
            lblPositionValue.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblPositionValue.Location = new Point(25, 80);
            lblPositionValue.Margin = new Padding(4, 0, 4, 0);
            lblPositionValue.Name = "lblPositionValue";
            lblPositionValue.Size = new Size(53, 20);
            lblPositionValue.TabIndex = 2;
            lblPositionValue.Text = "label1";
            // 
            // lblDepartmentValue
            // 
            lblDepartmentValue.AutoSize = true;
            lblDepartmentValue.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblDepartmentValue.Location = new Point(25, 50);
            lblDepartmentValue.Margin = new Padding(4, 0, 4, 0);
            lblDepartmentValue.Name = "lblDepartmentValue";
            lblDepartmentValue.Size = new Size(53, 20);
            lblDepartmentValue.TabIndex = 1;
            lblDepartmentValue.Text = "label1";
            // 
            // lblFullNameValue
            // 
            lblFullNameValue.AutoSize = true;
            lblFullNameValue.Font = new Font("Microsoft Sans Serif", 10.2F);
            lblFullNameValue.Location = new Point(25, 20);
            lblFullNameValue.Margin = new Padding(4, 0, 4, 0);
            lblFullNameValue.Name = "lblFullNameValue";
            lblFullNameValue.Size = new Size(53, 20);
            lblFullNameValue.TabIndex = 0;
            lblFullNameValue.Text = "label1";
            // 
            // gbEditableData
            // 
            gbEditableData.BackgroundImage = (Image)resources.GetObject("gbEditableData.BackgroundImage");
            gbEditableData.Controls.Add(txtElibraryLink);
            gbEditableData.Controls.Add(linkElibraryLink);
            gbEditableData.Controls.Add(label5);
            gbEditableData.Controls.Add(txtNewPassword);
            gbEditableData.Controls.Add(label4);
            gbEditableData.Controls.Add(txtLogin);
            gbEditableData.Controls.Add(label3);
            gbEditableData.Controls.Add(txtEmail);
            gbEditableData.Controls.Add(label2);
            gbEditableData.Controls.Add(txtPhone);
            gbEditableData.Controls.Add(label1);
            gbEditableData.Location = new Point(2, 147);
            gbEditableData.Margin = new Padding(4, 3, 4, 3);
            gbEditableData.Name = "gbEditableData";
            gbEditableData.Padding = new Padding(4, 3, 4, 3);
            gbEditableData.Size = new Size(722, 250);
            gbEditableData.TabIndex = 1;
            gbEditableData.TabStop = false;
            gbEditableData.Text = "Отредактировать свои данные";
            // 
            // txtElibraryLink
            // 
            txtElibraryLink.Location = new Point(230, 192);
            txtElibraryLink.Margin = new Padding(4, 3, 4, 3);
            txtElibraryLink.Name = "txtElibraryLink";
            txtElibraryLink.Size = new Size(479, 27);
            txtElibraryLink.TabIndex = 10;
            // 
            // linkElibraryLink
            // 
            linkElibraryLink.AutoSize = true;
            linkElibraryLink.Location = new Point(234, 195);
            linkElibraryLink.Margin = new Padding(4, 0, 4, 0);
            linkElibraryLink.Name = "linkElibraryLink";
            linkElibraryLink.Size = new Size(84, 20);
            linkElibraryLink.TabIndex = 9;
            linkElibraryLink.TabStop = true;
            linkElibraryLink.Text = "linkLabel1";
            linkElibraryLink.LinkClicked += linkElibraryLink_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 195);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(184, 20);
            label5.TabIndex = 8;
            label5.Text = "Профиль на e-library:";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(188, 150);
            txtNewPassword.Margin = new Padding(4, 3, 4, 3);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(522, 27);
            txtNewPassword.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 153);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(134, 20);
            label4.TabIndex = 6;
            label4.Text = "Новый пароль:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(122, 112);
            txtLogin.Margin = new Padding(4, 3, 4, 3);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(586, 27);
            txtLogin.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 115);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 4;
            label3.Text = "Логин:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(122, 67);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(586, 27);
            txtEmail.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 70);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Почта:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(122, 27);
            txtPhone.Margin = new Padding(4, 3, 4, 3);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(586, 27);
            txtPhone.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 30);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 0;
            label1.Text = "Телефон:";
            // 
            // pnlButtons
            // 
            pnlButtons.BackgroundImage = (Image)resources.GetObject("pnlButtons.BackgroundImage");
            pnlButtons.Controls.Add(btnEditElibrary);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Location = new Point(2, 422);
            pnlButtons.Margin = new Padding(4, 3, 4, 3);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(722, 55);
            pnlButtons.TabIndex = 2;
            // 
            // btnEditElibrary
            // 
            btnEditElibrary.BackColor = Color.Coral;
            btnEditElibrary.ForeColor = SystemColors.ControlDarkDark;
            btnEditElibrary.Location = new Point(234, 9);
            btnEditElibrary.Margin = new Padding(4, 3, 4, 3);
            btnEditElibrary.Name = "btnEditElibrary";
            btnEditElibrary.Size = new Size(215, 38);
            btnEditElibrary.TabIndex = 2;
            btnEditElibrary.Text = "✏️ Изменить";
            btnEditElibrary.UseVisualStyleBackColor = false;
            btnEditElibrary.Click += btnEditElibrary_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.ForeColor = SystemColors.ControlDarkDark;
            btnCancel.Location = new Point(531, 9);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(179, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "✖ Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.PaleGreen;
            btnSave.ForeColor = SystemColors.ControlDarkDark;
            btnSave.Location = new Point(26, 9);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(184, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // TeacherDataForm
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(728, 479);
            Controls.Add(pnlButtons);
            Controls.Add(gbEditableData);
            Controls.Add(pnlInfo);
            Font = new Font("Microsoft Sans Serif", 10.2F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TeacherDataForm";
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
        private Label lblRoleValue;
        private Label lblPositionValue;
        private Label lblDepartmentValue;
        private Label lblFullNameValue;
        private GroupBox gbEditableData;
        private Label label3;
        private TextBox txtEmail;
        private Label label2;
        private TextBox txtPhone;
        private Label label1;
        private TextBox txtNewPassword;
        private Label label4;
        private TextBox txtLogin;
        private Panel pnlButtons;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtElibraryLink;
        private LinkLabel linkElibraryLink;
        private Label label5;
        private Button btnEditElibrary;
    }
}