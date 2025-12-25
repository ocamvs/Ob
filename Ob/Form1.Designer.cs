namespace Ob
{
    partial class Form1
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
            подразделенияToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            типыОборудыванияToolStripMenuItem = new ToolStripMenuItem();
            оборудываниеToolStripMenuItem = new ToolStripMenuItem();
            оборудованиеToolStripMenuItem = new ToolStripMenuItem();
            историяПеремещенияToolStripMenuItem = new ToolStripMenuItem();
            лицензииПОToolStripMenuItem = new ToolStripMenuItem();
            установленноеПОToolStripMenuItem1 = new ToolStripMenuItem();
            лицензииПОToolStripMenuItem1 = new ToolStripMenuItem();
            добавитьToolStripMenuItem = new ToolStripMenuItem();
            удалитьToolStripMenuItem = new ToolStripMenuItem();
            редактироватьToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            переместитьToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, оборудываниеToolStripMenuItem, лицензииПОToolStripMenuItem, добавитьToolStripMenuItem, удалитьToolStripMenuItem, редактироватьToolStripMenuItem, переместитьToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { подразделенияToolStripMenuItem, сотрудникиToolStripMenuItem, типыОборудыванияToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(94, 20);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // подразделенияToolStripMenuItem
            // 
            подразделенияToolStripMenuItem.Name = "подразделенияToolStripMenuItem";
            подразделенияToolStripMenuItem.Size = new Size(187, 22);
            подразделенияToolStripMenuItem.Text = "Подразделения";
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(187, 22);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            // 
            // типыОборудыванияToolStripMenuItem
            // 
            типыОборудыванияToolStripMenuItem.Name = "типыОборудыванияToolStripMenuItem";
            типыОборудыванияToolStripMenuItem.Size = new Size(187, 22);
            типыОборудыванияToolStripMenuItem.Text = "Типы оборудывания";
            // 
            // оборудываниеToolStripMenuItem
            // 
            оборудываниеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оборудованиеToolStripMenuItem, историяПеремещенияToolStripMenuItem });
            оборудываниеToolStripMenuItem.Name = "оборудываниеToolStripMenuItem";
            оборудываниеToolStripMenuItem.Size = new Size(100, 20);
            оборудываниеToolStripMenuItem.Text = "Оборудование";
            // 
            // оборудованиеToolStripMenuItem
            // 
            оборудованиеToolStripMenuItem.Name = "оборудованиеToolStripMenuItem";
            оборудованиеToolStripMenuItem.Size = new Size(202, 22);
            оборудованиеToolStripMenuItem.Text = "Оборудование";
            // 
            // историяПеремещенияToolStripMenuItem
            // 
            историяПеремещенияToolStripMenuItem.Name = "историяПеремещенияToolStripMenuItem";
            историяПеремещенияToolStripMenuItem.Size = new Size(202, 22);
            историяПеремещенияToolStripMenuItem.Text = "История перемещения";
            // 
            // лицензииПОToolStripMenuItem
            // 
            лицензииПОToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { установленноеПОToolStripMenuItem1, лицензииПОToolStripMenuItem1 });
            лицензииПОToolStripMenuItem.Name = "лицензииПОToolStripMenuItem";
            лицензииПОToolStripMenuItem.Size = new Size(173, 20);
            лицензииПОToolStripMenuItem.Text = "Программное обеспечение";
            лицензииПОToolStripMenuItem.Click += лицензииПОToolStripMenuItem_Click;
            // 
            // установленноеПОToolStripMenuItem1
            // 
            установленноеПОToolStripMenuItem1.Name = "установленноеПОToolStripMenuItem1";
            установленноеПОToolStripMenuItem1.Size = new Size(180, 22);
            установленноеПОToolStripMenuItem1.Text = "Установленное ПО";
            // 
            // лицензииПОToolStripMenuItem1
            // 
            лицензииПОToolStripMenuItem1.Name = "лицензииПОToolStripMenuItem1";
            лицензииПОToolStripMenuItem1.Size = new Size(180, 22);
            лицензииПОToolStripMenuItem1.Text = "Лицензии ПО";
            // 
            // добавитьToolStripMenuItem
            // 
            добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            добавитьToolStripMenuItem.Size = new Size(71, 20);
            добавитьToolStripMenuItem.Text = "Добавить";
            // 
            // удалитьToolStripMenuItem
            // 
            удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            удалитьToolStripMenuItem.Size = new Size(63, 20);
            удалитьToolStripMenuItem.Text = "Удалить";
            // 
            // редактироватьToolStripMenuItem
            // 
            редактироватьToolStripMenuItem.Name = "редактироватьToolStripMenuItem";
            редактироватьToolStripMenuItem.Size = new Size(99, 20);
            редактироватьToolStripMenuItem.Text = "Редактировать";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 24);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 426);
            dataGridView1.TabIndex = 1;
            // 
            // переместитьToolStripMenuItem
            // 
            переместитьToolStripMenuItem.Name = "переместитьToolStripMenuItem";
            переместитьToolStripMenuItem.Size = new Size(91, 20);
            переместитьToolStripMenuItem.Text = "Переместить";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem подразделенияToolStripMenuItem;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem типыОборудыванияToolStripMenuItem;
        private ToolStripMenuItem оборудываниеToolStripMenuItem;
        private ToolStripMenuItem оборудованиеToolStripMenuItem;
        private ToolStripMenuItem историяПеремещенияToolStripMenuItem;
        private ToolStripMenuItem лицензииПОToolStripMenuItem;
        private ToolStripMenuItem установленноеПОToolStripMenuItem1;
        private ToolStripMenuItem лицензииПОToolStripMenuItem1;
        private ToolStripMenuItem добавитьToolStripMenuItem;
        private ToolStripMenuItem удалитьToolStripMenuItem;
        private ToolStripMenuItem редактироватьToolStripMenuItem;
        private ToolStripMenuItem переместитьToolStripMenuItem;
        private DataGridView dataGridView1;
    }
}
