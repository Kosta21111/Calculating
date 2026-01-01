namespace Проверка_счёта
{
    partial class EnterName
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
            this.Accept = new System.Windows.Forms.Button();
            this.LiderTable = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.LiderTable)).BeginInit();
            this.SuspendLayout();
            // 
            // Accept
            // 
            this.Accept.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Accept.Location = new System.Drawing.Point(497, 531);
            this.Accept.Name = "Accept";
            this.Accept.Size = new System.Drawing.Size(226, 99);
            this.Accept.TabIndex = 1;
            this.Accept.Text = "ОК";
            this.Accept.UseVisualStyleBackColor = true;
            this.Accept.Click += new System.EventHandler(this.Accept_Click);
            // 
            // LiderTable
            // 
            this.LiderTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.LiderTable.Location = new System.Drawing.Point(94, 47);
            this.LiderTable.Name = "LiderTable";
            this.LiderTable.RowHeadersWidth = 51;
            this.LiderTable.RowTemplate.Height = 24;
            this.LiderTable.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.LiderTable.Size = new System.Drawing.Size(1029, 478);
            this.LiderTable.TabIndex = 2;
            // 
            // EnterName
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1364, 824);
            this.Controls.Add(this.LiderTable);
            this.Controls.Add(this.Accept);
            this.Name = "EnterName";
            this.Text = "Таблица лидеров";
            this.Load += new System.EventHandler(this.EnterName_Load);
            ((System.ComponentModel.ISupportInitialize)(this.LiderTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Accept;
        private System.Windows.Forms.DataGridView LiderTable;
    }
}