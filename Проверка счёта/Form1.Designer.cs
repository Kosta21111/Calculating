namespace Проверка_счёта
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.меню1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.уровеньСложностиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.легкоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.нормальноToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сложноToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.кошмарToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.описаниеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выйтиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выйтиToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.за5МинутToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.подсказкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.таблицаУмноженияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.перемножениеСложныхЧиселToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.PlayersList = new System.Windows.Forms.ComboBox();
            this.AddNewPlayer = new System.Windows.Forms.Button();
            this.PlayerTextBox = new System.Windows.Forms.TextBox();
            this.ChoisedPlayer = new System.Windows.Forms.Label();
            this.BestPlayers = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.меню1ToolStripMenuItem,
            this.подсказкиToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1924, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // меню1ToolStripMenuItem
            // 
            this.меню1ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.уровеньСложностиToolStripMenuItem,
            this.описаниеToolStripMenuItem,
            this.выйтиToolStripMenuItem,
            this.выйтиToolStripMenuItem1,
            this.за5МинутToolStripMenuItem});
            this.меню1ToolStripMenuItem.Name = "меню1ToolStripMenuItem";
            this.меню1ToolStripMenuItem.Size = new System.Drawing.Size(57, 26);
            this.меню1ToolStripMenuItem.Text = "Игра";
            // 
            // уровеньСложностиToolStripMenuItem
            // 
            this.уровеньСложностиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.легкоToolStripMenuItem,
            this.нормальноToolStripMenuItem,
            this.сложноToolStripMenuItem,
            this.кошмарToolStripMenuItem});
            this.уровеньСложностиToolStripMenuItem.Name = "уровеньСложностиToolStripMenuItem";
            this.уровеньСложностиToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.уровеньСложностиToolStripMenuItem.Text = "Уровень сложности";
            // 
            // легкоToolStripMenuItem
            // 
            this.легкоToolStripMenuItem.Name = "легкоToolStripMenuItem";
            this.легкоToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.легкоToolStripMenuItem.Text = "Легко";
            this.легкоToolStripMenuItem.Click += new System.EventHandler(this.легкоToolStripMenuItem_Click);
            // 
            // нормальноToolStripMenuItem
            // 
            this.нормальноToolStripMenuItem.Name = "нормальноToolStripMenuItem";
            this.нормальноToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.нормальноToolStripMenuItem.Text = "Нормально";
            this.нормальноToolStripMenuItem.Click += new System.EventHandler(this.нормальноToolStripMenuItem_Click);
            // 
            // сложноToolStripMenuItem
            // 
            this.сложноToolStripMenuItem.Name = "сложноToolStripMenuItem";
            this.сложноToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.сложноToolStripMenuItem.Text = "Сложно";
            this.сложноToolStripMenuItem.Click += new System.EventHandler(this.сложноToolStripMenuItem_Click);
            // 
            // кошмарToolStripMenuItem
            // 
            this.кошмарToolStripMenuItem.Name = "кошмарToolStripMenuItem";
            this.кошмарToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.кошмарToolStripMenuItem.Text = "Кошмар";
            this.кошмарToolStripMenuItem.Click += new System.EventHandler(this.кошмарToolStripMenuItem_Click);
            // 
            // описаниеToolStripMenuItem
            // 
            this.описаниеToolStripMenuItem.Name = "описаниеToolStripMenuItem";
            this.описаниеToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.описаниеToolStripMenuItem.Text = "Описание";
            this.описаниеToolStripMenuItem.Click += new System.EventHandler(this.описаниеToolStripMenuItem_Click);
            // 
            // выйтиToolStripMenuItem
            // 
            this.выйтиToolStripMenuItem.Name = "выйтиToolStripMenuItem";
            this.выйтиToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.выйтиToolStripMenuItem.Text = "Начать игру";
            this.выйтиToolStripMenuItem.Click += new System.EventHandler(this.выйтиToolStripMenuItem_Click);
            // 
            // выйтиToolStripMenuItem1
            // 
            this.выйтиToolStripMenuItem1.Name = "выйтиToolStripMenuItem1";
            this.выйтиToolStripMenuItem1.Size = new System.Drawing.Size(231, 26);
            this.выйтиToolStripMenuItem1.Text = "Выйти";
            this.выйтиToolStripMenuItem1.Click += new System.EventHandler(this.выйтиToolStripMenuItem1_Click);
            // 
            // за5МинутToolStripMenuItem
            // 
            this.за5МинутToolStripMenuItem.Name = "за5МинутToolStripMenuItem";
            this.за5МинутToolStripMenuItem.Size = new System.Drawing.Size(231, 26);
            this.за5МинутToolStripMenuItem.Text = "За 5 минут";
            this.за5МинутToolStripMenuItem.Click += new System.EventHandler(this.за5МинутToolStripMenuItem_Click);
            // 
            // подсказкиToolStripMenuItem
            // 
            this.подсказкиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.таблицаУмноженияToolStripMenuItem,
            this.перемножениеСложныхЧиселToolStripMenuItem});
            this.подсказкиToolStripMenuItem.Name = "подсказкиToolStripMenuItem";
            this.подсказкиToolStripMenuItem.Size = new System.Drawing.Size(96, 26);
            this.подсказкиToolStripMenuItem.Text = "Подсказки";
            // 
            // таблицаУмноженияToolStripMenuItem
            // 
            this.таблицаУмноженияToolStripMenuItem.Name = "таблицаУмноженияToolStripMenuItem";
            this.таблицаУмноженияToolStripMenuItem.Size = new System.Drawing.Size(312, 26);
            this.таблицаУмноженияToolStripMenuItem.Text = "Таблица умножения";
            this.таблицаУмноженияToolStripMenuItem.Click += new System.EventHandler(this.таблицаУмноженияToolStripMenuItem_Click);
            // 
            // перемножениеСложныхЧиселToolStripMenuItem
            // 
            this.перемножениеСложныхЧиселToolStripMenuItem.Name = "перемножениеСложныхЧиселToolStripMenuItem";
            this.перемножениеСложныхЧиселToolStripMenuItem.Size = new System.Drawing.Size(312, 26);
            this.перемножениеСложныхЧиселToolStripMenuItem.Text = "Перемножение сложных чисел";
            this.перемножениеСложныхЧиселToolStripMenuItem.Click += new System.EventHandler(this.перемножениеСложныхЧиселToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(964, 118);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 36);
            this.button1.TabIndex = 2;
            this.button1.Text = "Дать ответ!";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(221, 29);
            this.label1.TabIndex = 3;
            this.label1.Text = "Времени осталось:";
            this.label1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(285, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "-";
            this.label2.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(232, 29);
            this.label3.TabIndex = 5;
            this.label3.Text = "Уровень сложности:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(319, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(24, 29);
            this.label4.TabIndex = 6;
            this.label4.Text = "-";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1130, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(24, 29);
            this.label5.TabIndex = 7;
            this.label5.Text = "-";
            this.label5.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(563, 118);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(24, 29);
            this.label6.TabIndex = 8;
            this.label6.Text = "-";
            this.label6.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.Location = new System.Drawing.Point(797, 113);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(138, 43);
            this.textBox1.TabIndex = 9;
            this.textBox1.Visible = false;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(245, 212);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(794, 39);
            this.label7.TabIndex = 10;
            this.label7.Text = "1*1=1  1*2=2  1*3=3  1*4=4  1*5=5  1*6=6  1*7=7  1*8=8  1*9=9";
            this.label7.Visible = false;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(245, 278);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(794, 39);
            this.label8.TabIndex = 11;
            this.label8.Text = "2*1=2  2*2=4  2*3=6  2*4=8  2*5=10  2*6=12  2*7=14  2*8=16  2*9=18";
            this.label8.Visible = false;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(245, 347);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(794, 39);
            this.label9.TabIndex = 12;
            this.label9.Text = "3*1=3  3*2=6  3*3=9  3*4=12  3*5=15  3*6=18  3*7=21  3*8=24  3*9=27";
            this.label9.Visible = false;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(245, 416);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(794, 39);
            this.label10.TabIndex = 13;
            this.label10.Text = "4*1=4  4*2=8  4*3=12  4*4=16  4*5=20  4*6=24  4*7=28  4*8=32  4*9=36";
            this.label10.Visible = false;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(245, 483);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(794, 39);
            this.label11.TabIndex = 14;
            this.label11.Text = "5*1=5  5*2=10  5*3=15  5*4=20  5*5=25  5*6=30  5*7=35  5*8=40  5*9=45";
            this.label11.Visible = false;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(245, 549);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(794, 39);
            this.label12.TabIndex = 15;
            this.label12.Text = "6*1=6  6*2=12  6*3=18  6*4=24  6*5=30  6*6=36  6*7=42  6*8=48  6*9=54";
            this.label12.Visible = false;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(245, 615);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(794, 39);
            this.label13.TabIndex = 16;
            this.label13.Text = "7*1=7  7*2=14  7*3=21  7*4=28  7*5=35  7*6=42  7*7=49  7*8=56  7*9=63";
            this.label13.Visible = false;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(245, 683);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(794, 39);
            this.label14.TabIndex = 17;
            this.label14.Text = "8*1=8  8*2=16  8*3=24  8*4=32  8*5=40  8*6=48  8*7=56  8*8=64  8*9=72";
            this.label14.Visible = false;
            // 
            // label15
            // 
            this.label15.Font = new System.Drawing.Font("Berlin Sans FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(245, 745);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(794, 39);
            this.label15.TabIndex = 18;
            this.label15.Text = "9*1=9  9*2=18  9*3=27  9*4=36  9*5=45  9*6=54  9*7=63  9*8=72  9*9=81";
            this.label15.Visible = false;
            // 
            // PlayersList
            // 
            this.PlayersList.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PlayersList.FormattingEnabled = true;
            this.PlayersList.Location = new System.Drawing.Point(1564, 238);
            this.PlayersList.Name = "PlayersList";
            this.PlayersList.Size = new System.Drawing.Size(280, 46);
            this.PlayersList.TabIndex = 20;
            // 
            // AddNewPlayer
            // 
            this.AddNewPlayer.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddNewPlayer.Location = new System.Drawing.Point(1365, 118);
            this.AddNewPlayer.Name = "AddNewPlayer";
            this.AddNewPlayer.Size = new System.Drawing.Size(193, 96);
            this.AddNewPlayer.TabIndex = 21;
            this.AddNewPlayer.Text = "Новый игрок";
            this.AddNewPlayer.UseVisualStyleBackColor = true;
            this.AddNewPlayer.Click += new System.EventHandler(this.AddNewPlayer_Click);
            // 
            // PlayerTextBox
            // 
            this.PlayerTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PlayerTextBox.Location = new System.Drawing.Point(1564, 151);
            this.PlayerTextBox.Multiline = true;
            this.PlayerTextBox.Name = "PlayerTextBox";
            this.PlayerTextBox.Size = new System.Drawing.Size(280, 43);
            this.PlayerTextBox.TabIndex = 22;
            // 
            // ChoisedPlayer
            // 
            this.ChoisedPlayer.AutoSize = true;
            this.ChoisedPlayer.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ChoisedPlayer.Location = new System.Drawing.Point(1310, 241);
            this.ChoisedPlayer.Name = "ChoisedPlayer";
            this.ChoisedPlayer.Size = new System.Drawing.Size(220, 39);
            this.ChoisedPlayer.TabIndex = 23;
            this.ChoisedPlayer.Text = "Выбран игрок:";
            // 
            // BestPlayers
            // 
            this.BestPlayers.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BestPlayers.Location = new System.Drawing.Point(1365, 309);
            this.BestPlayers.Name = "BestPlayers";
            this.BestPlayers.Size = new System.Drawing.Size(193, 96);
            this.BestPlayers.TabIndex = 24;
            this.BestPlayers.Text = "Таблица лидеров";
            this.BestPlayers.UseVisualStyleBackColor = true;
            this.BestPlayers.Click += new System.EventHandler(this.BestPlayers_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.BestPlayers);
            this.Controls.Add(this.ChoisedPlayer);
            this.Controls.Add(this.PlayerTextBox);
            this.Controls.Add(this.AddNewPlayer);
            this.Controls.Add(this.PlayersList);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem меню1ToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem уровеньСложностиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem легкоToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem нормальноToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сложноToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem кошмарToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem описаниеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выйтиToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolStripMenuItem выйтиToolStripMenuItem1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ToolStripMenuItem подсказкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem таблицаУмноженияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem перемножениеСложныхЧиселToolStripMenuItem;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ToolStripMenuItem за5МинутToolStripMenuItem;
        private System.Windows.Forms.ComboBox PlayersList;
        private System.Windows.Forms.Button AddNewPlayer;
        private System.Windows.Forms.TextBox PlayerTextBox;
        private System.Windows.Forms.Label ChoisedPlayer;
        private System.Windows.Forms.Button BestPlayers;
    }
}

