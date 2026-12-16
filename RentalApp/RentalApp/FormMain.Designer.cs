namespace RentalApp
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            клиентыToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            жанрыToolStripMenuItem = new ToolStripMenuItem();
            дискиToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            прокатToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            документСоСправочникамиToolStripMenuItem = new ToolStripMenuItem();
            движениеДискаToolStripMenuItem = new ToolStripMenuItem();
            распределениеДисковToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { клиентыToolStripMenuItem, сотрудникиToolStripMenuItem, жанрыToolStripMenuItem, дискиToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // клиентыToolStripMenuItem
            // 
            клиентыToolStripMenuItem.Name = "клиентыToolStripMenuItem";
            клиентыToolStripMenuItem.Size = new Size(174, 26);
            клиентыToolStripMenuItem.Text = "Клиенты";
            клиентыToolStripMenuItem.Click += клиентыToolStripMenuItem_Click;
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(174, 26);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            сотрудникиToolStripMenuItem.Click += сотрудникиToolStripMenuItem_Click;
            // 
            // жанрыToolStripMenuItem
            // 
            жанрыToolStripMenuItem.Name = "жанрыToolStripMenuItem";
            жанрыToolStripMenuItem.Size = new Size(174, 26);
            жанрыToolStripMenuItem.Text = "Жанры";
            жанрыToolStripMenuItem.Click += жанрыToolStripMenuItem_Click;
            // 
            // дискиToolStripMenuItem
            // 
            дискиToolStripMenuItem.Name = "дискиToolStripMenuItem";
            дискиToolStripMenuItem.Size = new Size(174, 26);
            дискиToolStripMenuItem.Text = "Диски";
            дискиToolStripMenuItem.Click += дискиToolStripMenuItem_Click;
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { прокатToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(95, 24);
            операцииToolStripMenuItem.Text = "Операции";
            // 
            // прокатToolStripMenuItem
            // 
            прокатToolStripMenuItem.Name = "прокатToolStripMenuItem";
            прокатToolStripMenuItem.Size = new Size(142, 26);
            прокатToolStripMenuItem.Text = "Прокат";
            прокатToolStripMenuItem.Click += прокатToolStripMenuItem_Click;
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { документСоСправочникамиToolStripMenuItem, движениеДискаToolStripMenuItem, распределениеДисковToolStripMenuItem });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(73, 24);
            отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // документСоСправочникамиToolStripMenuItem
            // 
            документСоСправочникамиToolStripMenuItem.Name = "документСоСправочникамиToolStripMenuItem";
            документСоСправочникамиToolStripMenuItem.Size = new Size(294, 26);
            документСоСправочникамиToolStripMenuItem.Text = "Документ со справочниками";
            документСоСправочникамиToolStripMenuItem.Click += ДокументСоСправочникамиToolStripMenuItem_Click;
            // 
            // движениеДискаToolStripMenuItem
            // 
            движениеДискаToolStripMenuItem.Name = "движениеДискаToolStripMenuItem";
            движениеДискаToolStripMenuItem.Size = new Size(294, 26);
            движениеДискаToolStripMenuItem.Text = "Движение диска";
            движениеДискаToolStripMenuItem.Click += движениеДискаToolStripMenuItem_Click;
            // 
            // распределениеДисковToolStripMenuItem
            // 
            распределениеДисковToolStripMenuItem.Name = "распределениеДисковToolStripMenuItem";
            распределениеДисковToolStripMenuItem.Size = new Size(294, 26);
            распределениеДисковToolStripMenuItem.Text = "Распределение дисков";
            распределениеДисковToolStripMenuItem.Click += распределениеДисковToolStripMenuItem_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Система проката дисков";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem клиентыToolStripMenuItem;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem жанрыToolStripMenuItem;
        private ToolStripMenuItem дискиToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem прокатToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem документСоСправочникамиToolStripMenuItem;
        private ToolStripMenuItem движениеДискаToolStripMenuItem;
        private ToolStripMenuItem распределениеДисковToolStripMenuItem;
    }
}
