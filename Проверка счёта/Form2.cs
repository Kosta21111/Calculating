using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Проверка_счёта
{
    public partial class EnterName : Form
    {
        public EnterName()
        {
            InitializeComponent();
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EnterName_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("Лидеры.txt");

            int lineCount = File.ReadAllLines("Лидеры.txt").Length;

            string[] names = new string[lineCount];
            int[] scores = new int[lineCount];

            for (int i = 0; i < lineCount; i++)
            {
                string[] line = sr.ReadLine().Split(';');
                names[i] = line[0];
                scores[i] = Convert.ToInt32(line[1]);
            }

            Array.Sort(scores, names);

            LiderTable.RowCount = lineCount;
            LiderTable.ColumnCount = 3;

            LiderTable.Font = new Font("Comic Sans MS", 16);

            LiderTable.Columns[0].HeaderCell.Value = "Место";
            LiderTable.Columns[1].HeaderCell.Value = "Игрок";
            LiderTable.Columns[2].HeaderCell.Value = "Число очков";

            LiderTable.Columns[0].Width = 80;
            LiderTable.Columns[1].Width = 300;
            LiderTable.Columns[2].Width = 300;

            for (int i = 0; i < lineCount; i++) 
            {
                LiderTable[0, i].Value = i + 1;
                LiderTable[1, i].Value = names[lineCount - 1 - i];
                LiderTable[2, i].Value = scores[lineCount - 1 - i];
                LiderTable.Rows[i].Height = 80;
            }

        }
    }
}
