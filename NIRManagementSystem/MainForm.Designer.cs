namespace NIRManagementSystem
{
    partial class MainForm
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
            mainMenuStrip = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            нИРToolStripMenuItem = new ToolStripMenuItem();
            всеНИРToolStripMenuItem = new ToolStripMenuItem();
            моиНИРToolStripMenuItem = new ToolStripMenuItem();
            добавитьНовуюНИРToolStripMenuItem = new ToolStripMenuItem();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            кафедрыToolStripMenuItem = new ToolStripMenuItem();
            должностиToolStripMenuItem = new ToolStripMenuItem();
            ученыеСтепениToolStripMenuItem = new ToolStripMenuItem();
            статусыНИРToolStripMenuItem = new ToolStripMenuItem();
            типыОтчетовToolStripMenuItem = new ToolStripMenuItem();
            типыДокументовToolStripMenuItem = new ToolStripMenuItem();
            пользовToolStripMenuItem = new ToolStripMenuItem();
            преподавателиToolStripMenuItem = new ToolStripMenuItem();
            студентыToolStripMenuItem = new ToolStripMenuItem();
            контрольToolStripMenuItem = new ToolStripMenuItem();
            этапыНИРToolStripMenuItem = new ToolStripMenuItem();
            просроченныеРаботыToolStripMenuItem = new ToolStripMenuItem();
            документыИОтчётыToolStripMenuItem = new ToolStripMenuItem();
            отчётыToolStripMenuItem = new ToolStripMenuItem();
            документыНИРToolStripMenuItem = new ToolStripMenuItem();
            журналToolStripMenuItem = new ToolStripMenuItem();
            журналДействийToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            администрированиеToolStripMenuItem = new ToolStripMenuItem();
            ролиИПраваToolStripMenuItem = new ToolStripMenuItem();
            lblWelcome = new Label();
            statusStrip1 = new StatusStrip();
            lblCurrentUser = new ToolStripStatusLabel();
            lblStatus = new ToolStripStatusLabel();
            panelDashboard = new Panel();
            dgvLastUpdates = new DataGridView();
            btnRefresh = new Button();
            gbCompleted = new GroupBox();
            lblCompleted = new Label();
            gbOverdue = new GroupBox();
            lblOverdue = new Label();
            gbInWork = new GroupBox();
            lblInWork = new Label();
            gbTotalNIR = new GroupBox();
            lblTotalNIR = new Label();
            mainMenuStrip.SuspendLayout();
            statusStrip1.SuspendLayout();
            panelDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLastUpdates).BeginInit();
            gbCompleted.SuspendLayout();
            gbOverdue.SuspendLayout();
            gbInWork.SuspendLayout();
            gbTotalNIR.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            mainMenuStrip.ImageScalingSize = new Size(20, 20);
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, нИРToolStripMenuItem, справочникиToolStripMenuItem, пользовToolStripMenuItem, контрольToolStripMenuItem, документыИОтчётыToolStripMenuItem, журналToolStripMenuItem, toolStripMenuItem1, администрированиеToolStripMenuItem });
            mainMenuStrip.Location = new Point(0, 0);
            mainMenuStrip.Name = "mainMenuStrip";
            mainMenuStrip.Size = new Size(876, 28);
            mainMenuStrip.TabIndex = 1;
            mainMenuStrip.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(136, 26);
            выходToolStripMenuItem.Text = "Выход";
            // 
            // нИРToolStripMenuItem
            // 
            нИРToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { всеНИРToolStripMenuItem, моиНИРToolStripMenuItem, добавитьНовуюНИРToolStripMenuItem });
            нИРToolStripMenuItem.Name = "нИРToolStripMenuItem";
            нИРToolStripMenuItem.Size = new Size(53, 24);
            нИРToolStripMenuItem.Text = "НИР";
            // 
            // всеНИРToolStripMenuItem
            // 
            всеНИРToolStripMenuItem.Name = "всеНИРToolStripMenuItem";
            всеНИРToolStripMenuItem.Size = new Size(242, 26);
            всеНИРToolStripMenuItem.Text = "Все НИР";
            // 
            // моиНИРToolStripMenuItem
            // 
            моиНИРToolStripMenuItem.Name = "моиНИРToolStripMenuItem";
            моиНИРToolStripMenuItem.Size = new Size(242, 26);
            моиНИРToolStripMenuItem.Text = "Мои НИР";
            // 
            // добавитьНовуюНИРToolStripMenuItem
            // 
            добавитьНовуюНИРToolStripMenuItem.Name = "добавитьНовуюНИРToolStripMenuItem";
            добавитьНовуюНИРToolStripMenuItem.Size = new Size(242, 26);
            добавитьНовуюНИРToolStripMenuItem.Text = "Добавить новую НИР";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { кафедрыToolStripMenuItem, должностиToolStripMenuItem, ученыеСтепениToolStripMenuItem, статусыНИРToolStripMenuItem, типыОтчетовToolStripMenuItem, типыДокументовToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // кафедрыToolStripMenuItem
            // 
            кафедрыToolStripMenuItem.Name = "кафедрыToolStripMenuItem";
            кафедрыToolStripMenuItem.Size = new Size(215, 26);
            кафедрыToolStripMenuItem.Text = "Кафедры";
            // 
            // должностиToolStripMenuItem
            // 
            должностиToolStripMenuItem.Name = "должностиToolStripMenuItem";
            должностиToolStripMenuItem.Size = new Size(215, 26);
            должностиToolStripMenuItem.Text = "Должности";
            // 
            // ученыеСтепениToolStripMenuItem
            // 
            ученыеСтепениToolStripMenuItem.Name = "ученыеСтепениToolStripMenuItem";
            ученыеСтепениToolStripMenuItem.Size = new Size(215, 26);
            ученыеСтепениToolStripMenuItem.Text = "Ученые степени";
            // 
            // статусыНИРToolStripMenuItem
            // 
            статусыНИРToolStripMenuItem.Name = "статусыНИРToolStripMenuItem";
            статусыНИРToolStripMenuItem.Size = new Size(215, 26);
            статусыНИРToolStripMenuItem.Text = "Статусы НИР";
            // 
            // типыОтчетовToolStripMenuItem
            // 
            типыОтчетовToolStripMenuItem.Name = "типыОтчетовToolStripMenuItem";
            типыОтчетовToolStripMenuItem.Size = new Size(215, 26);
            типыОтчетовToolStripMenuItem.Text = "Типы отчетов";
            // 
            // типыДокументовToolStripMenuItem
            // 
            типыДокументовToolStripMenuItem.Name = "типыДокументовToolStripMenuItem";
            типыДокументовToolStripMenuItem.Size = new Size(215, 26);
            типыДокументовToolStripMenuItem.Text = "Типы документов";
            // 
            // пользовToolStripMenuItem
            // 
            пользовToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { преподавателиToolStripMenuItem, студентыToolStripMenuItem });
            пользовToolStripMenuItem.Name = "пользовToolStripMenuItem";
            пользовToolStripMenuItem.Size = new Size(122, 24);
            пользовToolStripMenuItem.Text = "Пользователи";
            // 
            // преподавателиToolStripMenuItem
            // 
            преподавателиToolStripMenuItem.Name = "преподавателиToolStripMenuItem";
            преподавателиToolStripMenuItem.Size = new Size(224, 26);
            преподавателиToolStripMenuItem.Text = "Преподаватели";
            // 
            // студентыToolStripMenuItem
            // 
            студентыToolStripMenuItem.Name = "студентыToolStripMenuItem";
            студентыToolStripMenuItem.Size = new Size(224, 26);
            студентыToolStripMenuItem.Text = "Студенты";
            // 
            // контрольToolStripMenuItem
            // 
            контрольToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { этапыНИРToolStripMenuItem, просроченныеРаботыToolStripMenuItem });
            контрольToolStripMenuItem.Name = "контрольToolStripMenuItem";
            контрольToolStripMenuItem.Size = new Size(90, 24);
            контрольToolStripMenuItem.Text = "Контроль";
            // 
            // этапыНИРToolStripMenuItem
            // 
            этапыНИРToolStripMenuItem.Name = "этапыНИРToolStripMenuItem";
            этапыНИРToolStripMenuItem.Size = new Size(255, 26);
            этапыНИРToolStripMenuItem.Text = "Этапы НИР";
            // 
            // просроченныеРаботыToolStripMenuItem
            // 
            просроченныеРаботыToolStripMenuItem.Name = "просроченныеРаботыToolStripMenuItem";
            просроченныеРаботыToolStripMenuItem.Size = new Size(255, 26);
            просроченныеРаботыToolStripMenuItem.Text = "Просроченные работы";
            // 
            // документыИОтчётыToolStripMenuItem
            // 
            документыИОтчётыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { отчётыToolStripMenuItem, документыНИРToolStripMenuItem });
            документыИОтчётыToolStripMenuItem.Name = "документыИОтчётыToolStripMenuItem";
            документыИОтчётыToolStripMenuItem.Size = new Size(166, 24);
            документыИОтчётыToolStripMenuItem.Text = "Документы и отчёты";
            // 
            // отчётыToolStripMenuItem
            // 
            отчётыToolStripMenuItem.Name = "отчётыToolStripMenuItem";
            отчётыToolStripMenuItem.Size = new Size(204, 26);
            отчётыToolStripMenuItem.Text = "Отчёты";
            // 
            // документыНИРToolStripMenuItem
            // 
            документыНИРToolStripMenuItem.Name = "документыНИРToolStripMenuItem";
            документыНИРToolStripMenuItem.Size = new Size(204, 26);
            документыНИРToolStripMenuItem.Text = "Документы НИР";
            // 
            // журналToolStripMenuItem
            // 
            журналToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { журналДействийToolStripMenuItem });
            журналToolStripMenuItem.Name = "журналToolStripMenuItem";
            журналToolStripMenuItem.Size = new Size(77, 24);
            журналToolStripMenuItem.Text = "Журнал";
            // 
            // журналДействийToolStripMenuItem
            // 
            журналДействийToolStripMenuItem.Name = "журналДействийToolStripMenuItem";
            журналДействийToolStripMenuItem.Size = new Size(214, 26);
            журналДействийToolStripMenuItem.Text = "Журнал действий";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(14, 24);
            // 
            // администрированиеToolStripMenuItem
            // 
            администрированиеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ролиИПраваToolStripMenuItem });
            администрированиеToolStripMenuItem.Name = "администрированиеToolStripMenuItem";
            администрированиеToolStripMenuItem.Size = new Size(170, 24);
            администрированиеToolStripMenuItem.Text = "Администрирование";
            // 
            // ролиИПраваToolStripMenuItem
            // 
            ролиИПраваToolStripMenuItem.Name = "ролиИПраваToolStripMenuItem";
            ролиИПраваToolStripMenuItem.Size = new Size(185, 26);
            ролиИПраваToolStripMenuItem.Text = "Роли и права";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Sitka Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblWelcome.Location = new Point(29, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(212, 29);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Добро пожаловать!";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblCurrentUser, lblStatus });
            statusStrip1.Location = new Point(0, 439);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(876, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(114, 20);
            lblCurrentUser.Text = "Пользователь: ";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(747, 20);
            lblStatus.Spring = true;
            lblStatus.Text = "toolStripStatusLabel1";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelDashboard
            // 
            panelDashboard.Controls.Add(dgvLastUpdates);
            panelDashboard.Controls.Add(btnRefresh);
            panelDashboard.Controls.Add(gbCompleted);
            panelDashboard.Controls.Add(gbOverdue);
            panelDashboard.Controls.Add(gbInWork);
            panelDashboard.Controls.Add(gbTotalNIR);
            panelDashboard.Controls.Add(statusStrip1);
            panelDashboard.Controls.Add(lblWelcome);
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Location = new Point(0, 28);
            panelDashboard.Name = "panelDashboard";
            panelDashboard.Size = new Size(876, 465);
            panelDashboard.TabIndex = 3;
            // 
            // dgvLastUpdates
            // 
            dgvLastUpdates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLastUpdates.Location = new Point(3, 248);
            dgvLastUpdates.Name = "dgvLastUpdates";
            dgvLastUpdates.RowHeadersWidth = 51;
            dgvLastUpdates.Size = new Size(870, 188);
            dgvLastUpdates.TabIndex = 7;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(719, 200);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(145, 28);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Обновить данные";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // gbCompleted
            // 
            gbCompleted.Controls.Add(lblCompleted);
            gbCompleted.Location = new Point(461, 52);
            gbCompleted.Name = "gbCompleted";
            gbCompleted.Size = new Size(184, 125);
            gbCompleted.TabIndex = 4;
            gbCompleted.TabStop = false;
            gbCompleted.Text = "Завершено";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(18, 30);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(17, 20);
            lblCompleted.TabIndex = 0;
            lblCompleted.Text = "0";
            // 
            // gbOverdue
            // 
            gbOverdue.Controls.Add(lblOverdue);
            gbOverdue.Location = new Point(680, 52);
            gbOverdue.Name = "gbOverdue";
            gbOverdue.Size = new Size(184, 125);
            gbOverdue.TabIndex = 5;
            gbOverdue.TabStop = false;
            gbOverdue.Text = "Просрочено";
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.Location = new Point(20, 30);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(17, 20);
            lblOverdue.TabIndex = 0;
            lblOverdue.Text = "0";
            // 
            // gbInWork
            // 
            gbInWork.Controls.Add(lblInWork);
            gbInWork.Location = new Point(235, 52);
            gbInWork.Name = "gbInWork";
            gbInWork.Size = new Size(184, 125);
            gbInWork.TabIndex = 3;
            gbInWork.TabStop = false;
            gbInWork.Text = "В работе";
            // 
            // lblInWork
            // 
            lblInWork.AutoSize = true;
            lblInWork.Location = new Point(21, 30);
            lblInWork.Name = "lblInWork";
            lblInWork.Size = new Size(17, 20);
            lblInWork.TabIndex = 0;
            lblInWork.Text = "0";
            // 
            // gbTotalNIR
            // 
            gbTotalNIR.Controls.Add(lblTotalNIR);
            gbTotalNIR.Location = new Point(12, 52);
            gbTotalNIR.Name = "gbTotalNIR";
            gbTotalNIR.Size = new Size(186, 125);
            gbTotalNIR.TabIndex = 2;
            gbTotalNIR.TabStop = false;
            gbTotalNIR.Text = "Всего НИР";
            // 
            // lblTotalNIR
            // 
            lblTotalNIR.AutoSize = true;
            lblTotalNIR.Location = new Point(15, 30);
            lblTotalNIR.Name = "lblTotalNIR";
            lblTotalNIR.Size = new Size(17, 20);
            lblTotalNIR.TabIndex = 0;
            lblTotalNIR.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(876, 493);
            Controls.Add(panelDashboard);
            Controls.Add(mainMenuStrip);
            IsMdiContainer = true;
            MainMenuStrip = mainMenuStrip;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Система управления и контроля НИР";
            mainMenuStrip.ResumeLayout(false);
            mainMenuStrip.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panelDashboard.ResumeLayout(false);
            panelDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLastUpdates).EndInit();
            gbCompleted.ResumeLayout(false);
            gbCompleted.PerformLayout();
            gbOverdue.ResumeLayout(false);
            gbOverdue.PerformLayout();
            gbInWork.ResumeLayout(false);
            gbInWork.PerformLayout();
            gbTotalNIR.ResumeLayout(false);
            gbTotalNIR.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem нИРToolStripMenuItem;
        private ToolStripMenuItem всеНИРToolStripMenuItem;
        private ToolStripMenuItem моиНИРToolStripMenuItem;
        private ToolStripMenuItem добавитьНовуюНИРToolStripMenuItem;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem кафедрыToolStripMenuItem;
        private ToolStripMenuItem должностиToolStripMenuItem;
        private ToolStripMenuItem ученыеСтепениToolStripMenuItem;
        private ToolStripMenuItem статусыНИРToolStripMenuItem;
        private ToolStripMenuItem типыОтчетовToolStripMenuItem;
        private ToolStripMenuItem типыДокументовToolStripMenuItem;
        private ToolStripMenuItem пользовToolStripMenuItem;
        private ToolStripMenuItem преподавателиToolStripMenuItem;
        private ToolStripMenuItem студентыToolStripMenuItem;
        private ToolStripMenuItem контрольToolStripMenuItem;
        private ToolStripMenuItem этапыНИРToolStripMenuItem;
        private ToolStripMenuItem просроченныеРаботыToolStripMenuItem;
        private ToolStripMenuItem документыИОтчётыToolStripMenuItem;
        private ToolStripMenuItem отчётыToolStripMenuItem;
        private ToolStripMenuItem документыНИРToolStripMenuItem;
        private ToolStripMenuItem журналToolStripMenuItem;
        private ToolStripMenuItem журналДействийToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem администрированиеToolStripMenuItem;
        private ToolStripMenuItem ролиИПраваToolStripMenuItem;
        private Label lblWelcome;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblCurrentUser;
        private ToolStripStatusLabel lblStatus;
        private Panel panelDashboard;
        private Button btnRefresh;
        private GroupBox gbCompleted;
        private Label lblCompleted;
        private GroupBox gbOverdue;
        private Label lblOverdue;
        private GroupBox gbInWork;
        private Label lblInWork;
        private GroupBox gbTotalNIR;
        private Label lblTotalNIR;
        private DataGridView dgvLastUpdates;
    }
}