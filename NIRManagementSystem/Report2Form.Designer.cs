namespace NIRManagementSystem
{
    partial class Report2Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblSelectTeacher = new Label();
            lblSearch = new Label();
            txtSearchTeacher = new TextBox();
            cmbTeacher = new ComboBox();
            lblPersonalInfo = new Label();
            lblTeacherFullNameLabel = new Label();
            lblTeacherFullName = new Label();
            lblPositionLabel = new Label();
            lblPosition = new Label();
            lblDepartmentLabel = new Label();
            lblDepartment = new Label();
            lblInstituteLabel = new Label();
            lblInstitute = new Label();
            lblEvents = new Label();
            dgvEvents = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            lblAwards = new Label();
            dgvAwards = new DataGridView();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            btnCreateReport = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAwards).BeginInit();
            SuspendLayout();
            // 
            // lblSelectTeacher
            // 
            lblSelectTeacher.AutoSize = true;
            lblSelectTeacher.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblSelectTeacher.ForeColor = Color.Black;
            lblSelectTeacher.Location = new Point(20, 20);
            lblSelectTeacher.Name = "lblSelectTeacher";
            lblSelectTeacher.Size = new Size(286, 22);
            lblSelectTeacher.TabIndex = 0;
            lblSelectTeacher.Text = "1. Выберите преподавателя:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Arial", 10F);
            lblSearch.Location = new Point(20, 50);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 19);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearchTeacher
            // 
            txtSearchTeacher.Font = new Font("Arial", 10F);
            txtSearchTeacher.Location = new Point(97, 45);
            txtSearchTeacher.Name = "txtSearchTeacher";
            txtSearchTeacher.Size = new Size(300, 27);
            txtSearchTeacher.TabIndex = 2;
            txtSearchTeacher.TextChanged += txtSearchTeacher_TextChanged;
            // 
            // cmbTeacher
            // 
            cmbTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeacher.Font = new Font("Arial", 10F);
            cmbTeacher.FormattingEnabled = true;
            cmbTeacher.Location = new Point(97, 78);
            cmbTeacher.Name = "cmbTeacher";
            cmbTeacher.Size = new Size(300, 27);
            cmbTeacher.TabIndex = 3;
            cmbTeacher.SelectedIndexChanged += cmbTeacher_SelectedIndexChanged;
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblPersonalInfo.ForeColor = Color.Black;
            lblPersonalInfo.Location = new Point(20, 125);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(359, 22);
            lblPersonalInfo.TabIndex = 4;
            lblPersonalInfo.Text = "2. Личные сведения преподавателя:";
            // 
            // lblTeacherFullNameLabel
            // 
            lblTeacherFullNameLabel.AutoSize = true;
            lblTeacherFullNameLabel.Font = new Font("Arial", 10F);
            lblTeacherFullNameLabel.Location = new Point(40, 155);
            lblTeacherFullNameLabel.Name = "lblTeacherFullNameLabel";
            lblTeacherFullNameLabel.Size = new Size(51, 19);
            lblTeacherFullNameLabel.TabIndex = 5;
            lblTeacherFullNameLabel.Text = "ФИО:";
            // 
            // lblTeacherFullName
            // 
            lblTeacherFullName.AutoSize = true;
            lblTeacherFullName.Font = new Font("Arial", 10F);
            lblTeacherFullName.Location = new Point(200, 155);
            lblTeacherFullName.Name = "lblTeacherFullName";
            lblTeacherFullName.Size = new Size(0, 19);
            lblTeacherFullName.TabIndex = 6;
            // 
            // lblPositionLabel
            // 
            lblPositionLabel.AutoSize = true;
            lblPositionLabel.Font = new Font("Arial", 10F);
            lblPositionLabel.Location = new Point(40, 185);
            lblPositionLabel.Name = "lblPositionLabel";
            lblPositionLabel.Size = new Size(100, 19);
            lblPositionLabel.TabIndex = 7;
            lblPositionLabel.Text = "Должность:";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Font = new Font("Arial", 10F);
            lblPosition.Location = new Point(200, 185);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(0, 19);
            lblPosition.TabIndex = 8;
            // 
            // lblDepartmentLabel
            // 
            lblDepartmentLabel.AutoSize = true;
            lblDepartmentLabel.Font = new Font("Arial", 10F);
            lblDepartmentLabel.Location = new Point(40, 215);
            lblDepartmentLabel.Name = "lblDepartmentLabel";
            lblDepartmentLabel.Size = new Size(83, 19);
            lblDepartmentLabel.TabIndex = 9;
            lblDepartmentLabel.Text = "Кафедра:";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Arial", 10F);
            lblDepartment.Location = new Point(200, 215);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(0, 19);
            lblDepartment.TabIndex = 10;
            // 
            // lblInstituteLabel
            // 
            lblInstituteLabel.AutoSize = true;
            lblInstituteLabel.Font = new Font("Arial", 10F);
            lblInstituteLabel.Location = new Point(40, 245);
            lblInstituteLabel.Name = "lblInstituteLabel";
            lblInstituteLabel.Size = new Size(86, 19);
            lblInstituteLabel.TabIndex = 11;
            lblInstituteLabel.Text = "Институт:";
            // 
            // lblInstitute
            // 
            lblInstitute.AutoSize = true;
            lblInstitute.Font = new Font("Arial", 10F);
            lblInstitute.Location = new Point(200, 245);
            lblInstitute.Name = "lblInstitute";
            lblInstitute.Size = new Size(0, 19);
            lblInstitute.TabIndex = 12;
            // 
            // lblEvents
            // 
            lblEvents.AutoSize = true;
            lblEvents.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblEvents.ForeColor = Color.Black;
            lblEvents.Location = new Point(20, 290);
            lblEvents.Name = "lblEvents";
            lblEvents.Size = new Size(281, 22);
            lblEvents.TabIndex = 13;
            lblEvents.Text = "3. Сведения о мероприятии:";
            // 
            // dgvEvents
            // 
            dgvEvents.AllowUserToAddRows = true;
            dgvEvents.AllowUserToDeleteRows = true;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.BackgroundColor = Color.White;
            dgvEvents.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(70, 130, 180);
            dataGridViewCellStyle1.Font = new Font("Arial", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEvents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvents.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Arial", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(70, 130, 180);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvEvents.DefaultCellStyle = dataGridViewCellStyle2;
            dgvEvents.Location = new Point(20, 320);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = false;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.RowHeadersWidth = 51;
            dgvEvents.Size = new Size(960, 150);
            dgvEvents.TabIndex = 14;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Тип мероприятия";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Масштаб";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Организатор";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Название";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Дата";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Место";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Ссылка";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // lblAwards
            // 
            lblAwards.AutoSize = true;
            lblAwards.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblAwards.ForeColor = Color.Black;
            lblAwards.Location = new Point(20, 490);
            lblAwards.Name = "lblAwards";
            lblAwards.Size = new Size(278, 22);
            lblAwards.TabIndex = 15;
            lblAwards.Text = "4. Сведения о награждении:";
            // 
            // dgvAwards
            // 
            dgvAwards.AllowUserToAddRows = true;
            dgvAwards.AllowUserToDeleteRows = true;
            dgvAwards.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAwards.BackgroundColor = Color.White;
            dgvAwards.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(70, 130, 180);
            dataGridViewCellStyle3.Font = new Font("Arial", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvAwards.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvAwards.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAwards.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10 });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Arial", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(70, 130, 180);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvAwards.DefaultCellStyle = dataGridViewCellStyle4;
            dgvAwards.Location = new Point(20, 520);
            dgvAwards.Name = "dgvAwards";
            dgvAwards.ReadOnly = false;
            dgvAwards.RowHeadersVisible = false;
            dgvAwards.RowHeadersWidth = 51;
            dgvAwards.Size = new Size(960, 150);
            dgvAwards.TabIndex = 16;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Вид награды";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "ФИО, номер группы";
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "Институт";
            dataGridViewTextBoxColumn10.MinimumWidth = 6;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // btnCreateReport
            // 
            btnCreateReport.BackColor = Color.FromArgb(70, 130, 180);
            btnCreateReport.FlatStyle = FlatStyle.Flat;
            btnCreateReport.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnCreateReport.ForeColor = Color.White;
            btnCreateReport.Location = new Point(20, 690);
            btnCreateReport.Name = "btnCreateReport";
            btnCreateReport.Size = new Size(200, 40);
            btnCreateReport.TabIndex = 17;
            btnCreateReport.Text = "Создать анкету";
            btnCreateReport.UseVisualStyleBackColor = false;
            btnCreateReport.Click += btnCreateReport_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Arial", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(230, 690);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // Report2Form
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1010, 758);
            Controls.Add(lblSelectTeacher);
            Controls.Add(lblSearch);
            Controls.Add(txtSearchTeacher);
            Controls.Add(cmbTeacher);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblTeacherFullNameLabel);
            Controls.Add(lblTeacherFullName);
            Controls.Add(lblPositionLabel);
            Controls.Add(lblPosition);
            Controls.Add(lblDepartmentLabel);
            Controls.Add(lblDepartment);
            Controls.Add(lblInstituteLabel);
            Controls.Add(lblInstitute);
            Controls.Add(lblEvents);
            Controls.Add(dgvEvents);
            Controls.Add(lblAwards);
            Controls.Add(dgvAwards);
            Controls.Add(btnCreateReport);
            Controls.Add(btnCancel);
            Font = new Font("Arial", 10F);
            MinimizeBox = false;
            Name = "Report2Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Анкета научного руководителя";
            Load += Report2Form_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAwards).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #region Компоненты формы

        private Label lblSelectTeacher;
        private Label lblSearch;
        private TextBox txtSearchTeacher;
        private ComboBox cmbTeacher;
        private Label lblPersonalInfo;
        private Label lblTeacherFullNameLabel;
        private Label lblTeacherFullName;
        private Label lblPositionLabel;
        private Label lblPosition;
        private Label lblDepartmentLabel;
        private Label lblDepartment;
        private Label lblInstituteLabel;
        private Label lblInstitute;
        private Label lblEvents;
        private DataGridView dgvEvents;
        private Label lblAwards;
        private DataGridView dgvAwards;
        private Button btnCreateReport;
        private Button btnCancel;

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
    }
}