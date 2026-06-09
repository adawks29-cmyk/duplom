namespace NIRManagementSystem
{
    partial class ParticipantSelectForm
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
            dgvParticipants = new DataGridView();
            lblRole = new Label();
            txtRole = new TextBox();
            btnSelect = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).BeginInit();
            SuspendLayout();
            // 
            // dgvParticipants
            // 
            dgvParticipants.AllowUserToAddRows = false;
            dgvParticipants.AllowUserToDeleteRows = false;
            dgvParticipants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvParticipants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParticipants.Location = new Point(20, 21);
            dgvParticipants.Name = "dgvParticipants";
            dgvParticipants.ReadOnly = true;
            dgvParticipants.RowHeadersWidth = 51;
            dgvParticipants.Size = new Size(600, 263);
            dgvParticipants.TabIndex = 0;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(20, 295);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(117, 20);
            lblRole.TabIndex = 1;
            lblRole.Text = "Роль в проекте:";
            // 
            // txtRole
            // 
            txtRole.Location = new Point(20, 321);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(600, 27);
            txtRole.TabIndex = 2;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(20, 358);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(120, 37);
            btnSelect.TabIndex = 3;
            btnSelect.Text = "✓ Выбрать";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(150, 358);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 37);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "✕ Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ParticipantSelectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(650, 411);
            Controls.Add(btnCancel);
            Controls.Add(btnSelect);
            Controls.Add(txtRole);
            Controls.Add(lblRole);
            Controls.Add(dgvParticipants);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ParticipantSelectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Выбор участника";
            ((System.ComponentModel.ISupportInitialize)dgvParticipants).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvParticipants;
        private Label lblRole;
        private TextBox txtRole;
        private Button btnSelect;
        private Button btnCancel;
    }
}