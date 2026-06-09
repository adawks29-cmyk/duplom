namespace NIRManagementSystem
{
    partial class ReportsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsForm));
            lblTitle = new Label();
            btnReport1 = new Button();
            btnReport2 = new Button();
            btnReport3 = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.ButtonHighlight;
            lblTitle.Location = new Point(89, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(158, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Выберите тип отчёта:";
            // 
            // btnReport1
            // 
            btnReport1.BackColor = SystemColors.ActiveCaption;
            btnReport1.Location = new Point(40, 51);
            btnReport1.Name = "btnReport1";
            btnReport1.Size = new Size(262, 32);
            btnReport1.TabIndex = 1;
            btnReport1.Text = "Служебная записка";
            btnReport1.UseVisualStyleBackColor = false;
            btnReport1.Click += btnReport1_Click;
            // 
            // btnReport2
            // 
            btnReport2.BackColor = SystemColors.ActiveCaption;
            btnReport2.Location = new Point(40, 89);
            btnReport2.Name = "btnReport2";
            btnReport2.Size = new Size(262, 32);
            btnReport2.TabIndex = 2;
            btnReport2.Text = "Анкета научного руководителя";
            btnReport2.UseVisualStyleBackColor = false;
            btnReport2.Click += btnReport2_Click;
            // 
            // btnReport3
            // 
            btnReport3.BackColor = SystemColors.ActiveCaption;
            btnReport3.Location = new Point(40, 127);
            btnReport3.Name = "btnReport3";
            btnReport3.Size = new Size(262, 51);
            btnReport3.TabIndex = 3;
            btnReport3.Text = "Форма представления информации";
            btnReport3.UseVisualStyleBackColor = false;
            btnReport3.Click += btnReport3_Click;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(327, 215);
            Controls.Add(btnReport3);
            Controls.Add(btnReport2);
            Controls.Add(btnReport1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчеты";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnReport1;
        private Button btnReport2;
        private Button btnReport3;
    }
}