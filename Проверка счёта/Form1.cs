using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.IO;

namespace Проверка_счёта
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool easy = false;
        bool normal = false;
        bool hard = false;
        bool extra = false;

        double score = 0;
        double time = 0;
        int totalQuestions = 0;
        int attempts = 0;
        double correctAnswer = 0;

        string PlayerName;
        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("Игроки.txt");

            int count = File.ReadAllLines("Игроки.txt").Length; 

            for (int i = 0; i < count; i++)
            {
                PlayersList.Items.Add(sr.ReadLine());
            }

            sr.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            time -= 0.1;
            label2.Text = Math.Round(time, 1).ToString();

            if (!endless)
            {
                if (Math.Round(time, 1) == 0)
                {
                    score += 0;
                    totalQuestions -= 1;
                    MessageBox.Show($"Неправильно! \n Ваш ответ: \n Правильный ответ: {correctAnswer}");
                    if (easy)
                    {
                        time = 60;

                        Random rand = new Random();

                        int tchislo_1 = rand.Next(1, 11);
                        int tchislo_2 = rand.Next(1, 11);
                        char[] operations = new char[3] { '+', '-', '*' };

                        char znak = operations[rand.Next(operations.Length)];
                        label6.Text = $"{tchislo_1} {znak} {tchislo_2}?";

                        correctAnswer = CalculateAnswer(tchislo_1, tchislo_2, znak);
                    }

                    else if (normal)
                    {
                        time = 45;

                        Random rand = new Random();

                        int tchislo_1 = rand.Next(-50, 51);
                        int tchislo_2 = rand.Next(-50, 51);
                        char[] operations = new char[3] { '+', '-', '*' };

                        char znak = operations[rand.Next(operations.Length)];
                        label6.Text = $"{tchislo_1} {znak} {tchislo_2}?";

                        correctAnswer = CalculateAnswer(tchislo_1, tchislo_2, znak);
                    }

                    else if (hard)
                    {
                        time = 30;

                        Random rand = new Random();

                        int tchislo_1 = rand.Next(-50, 51);
                        int tchislo_2 = rand.Next(-50, 51);
                        int tchislo_3 = rand.Next(-50, 51);

                        char[] operations = new char[3] { '+', '-', '*' };

                        char znak_1 = operations[rand.Next(operations.Length)];
                        char znak_2 = operations[rand.Next(operations.Length - 1)];
                        label6.Text = $"{tchislo_1} {znak_1} {tchislo_2} {znak_2} {tchislo_3}?";

                        correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak_1, znak_2);
                    }

                    else
                    {
                        time = 30;

                        Random rand = new Random();

                        int tchislo_1 = rand.Next(-100, 101);
                        int tchislo_2 = rand.Next(-100, 101);
                        int tchislo_3 = rand.Next(-100, 101);

                        char[] operations = new char[3] { '+', '-', '*' };

                        char znak_1 = operations[rand.Next(operations.Length)];
                        char znak_2 = '*';
                        label6.Text = $"{tchislo_1} {znak_1} {tchislo_2} {znak_2} {tchislo_3}?";

                        correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak_1, znak_2);
                    }
                }

            }
            else
            {
                if (Math.Round(time, 1) == 0)
                {
                    MessageBox.Show($"{Endless(score)}");
                }
            }

            label2.Text = Math.Round(time, 1).ToString();
        }

        private void легкоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            easy = true;
            normal = false;
            hard = false;
            extra = false;
            label4.Text = "Легко";
            label4.ForeColor = Color.Green;

            totalQuestions = 15;
            attempts = 15;
        }

        private void нормальноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            easy = false;
            normal = true;
            hard = false;
            extra = false;
            label4.Text = "Нормально";
            label4.ForeColor = Color.DarkGreen;

            totalQuestions = 25;
            attempts = 25;
        }

        private void сложноToolStripMenuItem_Click(object sender, EventArgs e)
        {
            easy = false;
            normal = false;
            hard = true;
            extra = false;
            label4.Text = "Сложно";
            label4.ForeColor = Color.Orange;

            totalQuestions = 40;
            attempts = 40;
        }

        private void кошмарToolStripMenuItem_Click(object sender, EventArgs e)
        {
            easy = false;
            normal = false;
            hard = false;
            extra = true;
            label4.Text = "Очень сложно!";
            label4.ForeColor = Color.Red;

            totalQuestions = 60;
            attempts = 60;
        }

        private void выйтиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            table = false;

            label7.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            label11.Visible = false;
            label12.Visible = false;
            label13.Visible = false;
            label14.Visible = false;
            label15.Visible = false;

            if (!easy && !normal && !hard && !extra)
            {
                MessageBox.Show("Выберите уровень сложности!");
            }
            
            if (easy)
            {
                label2.Text = "60";
                time = 60;

                label5.Text = "0";
                label1.Visible = true;
                label2.Visible = true;
                label5.Visible = true;
                label6.Visible = true;

                button1.Visible = true;

                textBox1.Visible = true;

                label3.Visible = false;
                label4.Visible = false;

                PlayerTextBox.Visible = false;
                PlayersList.Visible = false;
                AddNewPlayer.Visible = false;
                ChoisedPlayer.Visible = false;

                timer1.Start();

                Random rand = new Random();

                totalQuestions = 15;

                int tchislo_1 = rand.Next(1, 11);
                int tchislo_2 = rand.Next(1, 11);

                char[] operations = new char[3] {'+', '-', '*'};

                char znak = operations[rand.Next(operations.Length)];
                label6.Text = $"{tchislo_1} {znak} {tchislo_2}?";

                correctAnswer = CalculateAnswer(tchislo_1, tchislo_2, znak);

            }

            else if (normal)
            {
                label2.Text = "45";
                time = 45;

                label5.Text = "0";
                label1.Visible = true;
                label2.Visible = true;
                label5.Visible = true;
                label6.Visible = true;

                button1.Visible = true;

                textBox1.Visible = true;

                label3.Visible = false;
                label4.Visible = false;

                PlayerTextBox.Visible = false;
                PlayersList.Visible = false;
                AddNewPlayer.Visible = false;
                ChoisedPlayer.Visible = false;

                timer1.Start();

                Random rand = new Random();

                totalQuestions = 25;

                int tchislo_1 = rand.Next(-50, 51);
                int tchislo_2 = rand.Next(-50, 51);

                char[] operations = new char[3] { '+', '-', '*' };

                char znak = operations[rand.Next(operations.Length)];
                label6.Text = $"{tchislo_1} {znak} {tchislo_2}?";

                correctAnswer = CalculateAnswer(tchislo_1, tchislo_2, znak);

            }

            else if (hard)
            {
                label2.Text = "30";
                time = 30;

                label5.Text = "0";
                label1.Visible = true;
                label2.Visible = true;
                label5.Visible = true;
                label6.Visible = true;

                button1.Visible = true;

                textBox1.Visible = true;

                label3.Visible = false;
                label4.Visible = false;

                PlayerTextBox.Visible = false;
                PlayersList.Visible = false;
                AddNewPlayer.Visible = false;
                ChoisedPlayer.Visible = false;

                timer1.Start();

                Random rand = new Random();

                totalQuestions = 40;

                int tchislo_1 = rand.Next(-50, 51);
                int tchislo_2 = rand.Next(-50, 51);
                int tchislo_3 = rand.Next(-50, 51);

                char[] operations = new char[3] { '+', '-', '*' };

                char znak_1 = operations[rand.Next(operations.Length)];
                char znak_2 = operations[rand.Next(operations.Length - 1)];
                label6.Text = $"{tchislo_1} {znak_1} {tchislo_2} {znak_2} {tchislo_3}?";

                correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak_1, znak_2);

            }

            else if (extra)
            {
                label2.Text = "30";
                time = 30;

                label5.Text = "0";
                label1.Visible = true;
                label2.Visible = true;
                label5.Visible = true;
                label6.Visible = true;

                button1.Visible = true;

                textBox1.Visible = true;

                label3.Visible = false;
                label4.Visible = false;

                PlayerTextBox.Visible = false;
                PlayersList.Visible = false;
                AddNewPlayer.Visible = false;
                ChoisedPlayer.Visible = false;

                timer1.Start();

                Random rand = new Random();

                totalQuestions = 60;

                int tchislo_1 = rand.Next(-100, 101);
                int tchislo_2 = rand.Next(-100, 101);
                int tchislo_3 = rand.Next(-100, 101);

                char[] operations = new char[3] { '+', '-', '*' };

                char znak_1 = operations[rand.Next(operations.Length)];
                char znak_2 = '*';
                label6.Text = $"{tchislo_1} {znak_1} {tchislo_2} {znak_2} {tchislo_3}?";

                correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak_1, znak_2);
            }

            else if (endless)
            {
                label2.Text = "300";
                time = 300;

                label5.Text = "0";
                label1.Visible = true;
                label2.Visible = true;
                label5.Visible = true;
                label6.Visible = true;

                button1.Visible = true;

                textBox1.Visible = true;

                label3.Visible = false;
                label4.Visible = false;

                PlayerTextBox.Visible = false;
                PlayersList.Visible = false;
                AddNewPlayer.Visible = false;
                ChoisedPlayer.Visible = false;

                timer1.Start();

                Random rand = new Random();

                totalQuestions = 40;

                int tchislo_1 = rand.Next(-50, 51);
                int tchislo_2 = rand.Next(-50, 51);
                int tchislo_3 = rand.Next(-50, 51);

                char[] operations = new char[3] { '+', '-', '*' };

                char znak_1 = operations[rand.Next(operations.Length)];
                char znak_2 = operations[rand.Next(operations.Length - 1)];
                label6.Text = $"{tchislo_1} {znak_1} {tchislo_2} {znak_2} {tchislo_3}?";

                correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak_1, znak_2);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            if (textBox1.Text != "")
            {
                double userAnswer = Convert.ToDouble(textBox1.Text);

                textBox1.Text = "";

                if (userAnswer == correctAnswer)
                {
                    score += 1;
                    label5.Text = score.ToString();
                }
                else
                {
                    if (!endless)
                    {
                        score += 0;
                        timer1.Stop();
                        MessageBox.Show($"Неправильно! \n Ваш ответ: {userAnswer} \n Правильный ответ: {correctAnswer}");
                        timer1.Start();
                    }
                    else
                    {
                        if (score > 0)
                        {
                            score -= 1;
                            label5.Text = score.ToString();
                        }
                        timer1.Stop();
                        MessageBox.Show($"Неправильно! \n Ваш ответ: {userAnswer} \n Правильный ответ: {correctAnswer}");
                        timer1.Start();
                    }
                }

                if (easy)
                {
                    label2.Text = "60";
                    time = 60;

                    label1.Visible = true;
                    label2.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;

                    button1.Visible = true;

                    textBox1.Visible = true;

                    label3.Visible = false;
                    label4.Visible = false;

                    PlayerTextBox.Visible = false;
                    PlayersList.Visible = false;
                    AddNewPlayer.Visible = false;
                    ChoisedPlayer.Visible = false;

                    timer1.Start();

                    Random rand = new Random();

                    int tchislo_1 = rand.Next(1, 11);
                    int tchislo_2 = rand.Next(1, 11);

                    char[] operations = new char[3] { '+', '-', '*' };

                    char znak = operations[rand.Next(operations.Length)];
                    label6.Text = $"{tchislo_1} {znak} {tchislo_2}?";

                    correctAnswer = CalculateAnswer(tchislo_1, tchislo_2, znak);

                }

                else if (normal)
                {
                    label2.Text = "45";
                    time = 45;

                    label1.Visible = true;
                    label2.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;

                    button1.Visible = true;

                    textBox1.Visible = true;

                    label3.Visible = false;
                    label4.Visible = false;

                    PlayerTextBox.Visible = false;
                    PlayersList.Visible = false;
                    AddNewPlayer.Visible = false;
                    ChoisedPlayer.Visible = false;

                    timer1.Start();

                    Random rand = new Random();

                    int tchislo_1 = rand.Next(-50, 51);
                    int tchislo_2 = rand.Next(-50, 51);

                    char[] operations = new char[3] { '+', '-', '*' };

                    char znak = operations[rand.Next(operations.Length)];
                    label6.Text = $"{tchislo_1} {znak} {tchislo_2}?";

                    correctAnswer = CalculateAnswer(tchislo_1, tchislo_2, znak);

                }

                else if (hard)
                {
                    label2.Text = "30";
                    time = 30;

                    label1.Visible = true;
                    label2.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;

                    button1.Visible = true;

                    textBox1.Visible = true;

                    label3.Visible = false;
                    label4.Visible = false;

                    PlayerTextBox.Visible = false;
                    PlayersList.Visible = false;
                    AddNewPlayer.Visible = false;
                    ChoisedPlayer.Visible = false;

                    timer1.Start();

                    Random rand = new Random();

                    int tchislo_1 = rand.Next(-50, 51);
                    int tchislo_2 = rand.Next(-50, 51);
                    int tchislo_3 = rand.Next(-50, 51);

                    char[] operations = new char[3] { '+', '-', '*' };

                    char znak1 = operations[rand.Next(operations.Length)];
                    char znak2 = operations[rand.Next(operations.Length - 1)];
                    label6.Text = $"{tchislo_1} {znak1} {tchislo_2} {znak2} {tchislo_3}?";

                    correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak1, znak2);

                }

                else if (extra)
                {
                    label2.Text = "30";
                    time = 30;

                    label1.Visible = true;
                    label2.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;

                    button1.Visible = true;

                    textBox1.Visible = true;

                    label3.Visible = false;
                    label4.Visible = false;

                    PlayerTextBox.Visible = false;
                    PlayersList.Visible = false;
                    AddNewPlayer.Visible = false;
                    ChoisedPlayer.Visible = false;

                    timer1.Start();

                    Random rand = new Random();

                    int tchislo_1 = rand.Next(-100, 101);
                    int tchislo_2 = rand.Next(-100, 101);
                    int tchislo_3 = rand.Next(-100, 101);

                    char[] operations = new char[3] { '+', '-', '*' };

                    char znak1 = operations[rand.Next(operations.Length)];
                    char znak2 = '*';
                    label6.Text = $"{tchislo_1} {znak1} {tchislo_2} {znak2} {tchislo_3}?";

                    correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak1, znak2);
                }

                else
                {

                    label1.Visible = true;
                    label2.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;

                    button1.Visible = true;

                    textBox1.Visible = true;

                    label3.Visible = false;
                    label4.Visible = false;

                    PlayerTextBox.Visible = false;
                    PlayersList.Visible = false;
                    AddNewPlayer.Visible = false;
                    ChoisedPlayer.Visible = false;

                    timer1.Start();

                    Random rand = new Random();

                    int tchislo_1 = rand.Next(-100, 101);
                    int tchislo_2 = rand.Next(-100, 101);
                    int tchislo_3 = rand.Next(-100, 101);

                    char[] operations = new char[3] { '+', '-', '*' };

                    char znak1 = operations[rand.Next(operations.Length)];
                    char znak2 = operations[rand.Next(operations.Length - 1)];
                    label6.Text = $"{tchislo_1} {znak1} {tchislo_2} {znak2} {tchislo_3}?";

                    correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak1, znak2);
                }

                totalQuestions -= 1;
                if (!endless)
                {
                    if (totalQuestions == 0)
                    {
                        timer1.Stop();
                        label1.Visible = false;
                        label2.Visible = false;

                        label6.Visible = false;
                        textBox1.Visible = false;
                        label5.Visible = false;

                        label3.Visible = true;
                        label4.Visible = true;

                        PlayerTextBox.Visible = true;
                        PlayersList.Visible = true;
                        AddNewPlayer.Visible = true;
                        ChoisedPlayer.Visible = true;


                        MessageBox.Show($"{Itog(attempts, score)}");
                        button1.Visible = false;

                        score = 0;
                        label5.Text = "0";
                    }
                }

            }
            timer1.Start();

            if (!endless)
            {

                if (totalQuestions == 0)
                {
                    timer1.Stop();
                }
            }

        }

        double CalculateAnswer(int x, int y, char operation)
        {
            switch (operation)
            {
                case '+':
                    return x + y;
                case '-':
                    return x - y;
                case '*':
                    return x * y;
                default:
                    throw new InvalidOperationException("Неизвестная операция");
            }
        }

        double CalculateAnswerModified(int x, int y, int z, char operation1, char operation2)
        {
            switch (operation1)
            {
                case '+':
                    switch (operation2)
                    {
                        case '+':
                            return x + y + z;
                        case '-':
                            return x + y - z;
                        case '*':
                            return x + y * z;
                        default:
                            throw new InvalidOperationException("Неизвестная операция");
                    }
                case '-':
                    switch (operation2)
                    {
                        case '+':
                            return x - y + z;
                        case '-':
                            return x - y - z;
                        case '*':
                            return x - y * z;
                        default:
                            throw new InvalidOperationException("Неизвестная операция");
                    }
                case '*':
                    switch (operation2)
                    {
                        case '+':
                            return x * y + z;
                        case '-':
                            return x * y - z;
                        case '*':
                            return x * y * z;
                        default:
                            throw new InvalidOperationException("Неизвестная операция");
                    }
                default:
                    throw new InvalidOperationException("Неизвестная операция");
            }
        }

        string Itog(int attempts, double score)
        {
            if (Convert.ToDouble(score / attempts) * 1f >= 0.9)
            {
                if (easy)
                {
                    return $"Отличные результаты! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Легко \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 5";
                }

                else if (normal)
                {
                    return $"Отличные результаты! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Нормально \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 5";
                }

                else if (hard)
                {
                    return $"Отличные результаты! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Сложно \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 5";
                }

                else
                {
                    return $"Отличные результаты! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Очень сложно! \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 5";
                }
            }

            else if (Convert.ToDouble(score / attempts) * 1f >= 0.75 && Convert.ToDouble(score / attempts) * 1f < 0.9)
            {
                if (easy)
                {
                    return $"Неплохие результаты, ещё немного, и Вы станете великим счетоводом! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Легко \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 4";
                }

                else if (normal)
                {
                    return $"Неплохие результаты, ещё немного, и Вы станете великим счетоводом! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Нормально \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 4";
                }

                else if (hard)
                {
                    return $"Неплохие результаты, ещё немного, и Вы станете великим счетоводом! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Сложно \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 4";
                }

                else
                {
                    return $"Неплохие результаты, ещё немного, и Вы станете великим счетоводом! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Очень сложно! \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 4";
                }
            }

            else if (Convert.ToDouble(score / attempts) * 1f >= 0.6 && Convert.ToDouble(score / attempts) * 1f < 0.75)
            {
                if (easy)
                {
                    return $"Печалька... Могло быть и лучше! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Легко \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 3";
                }

                else if (normal)
                {
                    return $"Печалька... Могло быть и лучше! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Нормально \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 3";
                }

                else if (hard)
                {
                    return $"Печалька... Могло быть и лучше! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Сложно \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 3";
                }

                else
                {
                    return $"Печалька... Могло быть и лучше! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Очень сложно! \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 3";
                }
            }

            else
            {
                if (easy)
                {
                    return $"Мда... С математикой у тебя явно не ладится. Есть к чему стремиться! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Легко \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 2";
                }

                else if (normal)
                {
                    return $"Мда... С математикой у тебя явно не ладится. Есть к чему стремиться! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Нормально \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 2";
                }

                else if (hard)
                {
                    return $"Мда... С математикой у тебя явно не ладится. Есть к чему стремиться! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Сложно \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 2";
                }

                else
                {
                    return $"Мда... С математикой у тебя явно не ладится. Есть к чему стремиться! Вы дали {Math.Round(Convert.ToDouble(score / attempts) * 1f * 100, 2)}% правильных ответов! \n Уровень сложности: Очень сложно! \n" +
                        $"Вопросов: {attempts} \n Правильных ответов: {score}\n Оценка: 2";
                }
            }
        }

        string Endless(double score)
        {
            endless = false;
            timer1.Stop();
            label1.Visible = false;
            label2.Visible = false;

            label6.Visible = false;
            textBox1.Visible = false;
            label5.Visible = false;

            label3.Visible = true;
            label4.Visible = true;

            button1.Visible = false;

            PlayerTextBox.Visible = true;
            PlayersList.Visible = true;
            AddNewPlayer.Visible = true;
            ChoisedPlayer.Visible = true;

            Dictionary<string, int> D = new Dictionary<string, int>(); // Словарь для хранения данных об игроках

            string a = $"Вы получили {score} очков!";

            // Читаем существующие данные из файла
            string filePath = "Лидеры.txt";

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string[] parts = line.Split(';');
                        if (parts.Length == 2)
                        {
                            string name = parts[0].Trim();
                            if (int.TryParse(parts[1].Trim(), out int existingScore))
                            {
                                // Если имя уже есть в словаре, выбираем максимальный результат
                                if (D.ContainsKey(name))
                                {
                                    D[name] = Math.Max(D[name], existingScore);
                                }
                                else
                                {
                                    D[name] = existingScore;
                                }
                            }
                        }
                    }
                }
            }

            // Обновляем или добавляем текущего игрока
            if (!string.IsNullOrEmpty(PlayerName))
            {
                int currentScoreInt = Convert.ToInt32(score);

                if (D.ContainsKey(PlayerName))
                {
                    // Если игрок уже есть, обновляем счет только если новый результат лучше
                    D[PlayerName] = Math.Max(D[PlayerName], currentScoreInt);
                }
                else
                {
                    // Если игрока нет, добавляем
                    D[PlayerName] = currentScoreInt;
                }
            }

            // Записываем обратно в файл (сортировка по убыванию очков)
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false))
                {
                    // Сортируем по очкам (по убыванию) и записываем
                    var sortedPlayers = D.OrderByDescending(pair => pair.Value);

                    foreach (var player in sortedPlayers)
                    {
                        sw.WriteLine($"{player.Key};{player.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении результатов: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            score = 0;
            label5.Text = "0";

            return a;
        }

        private void описаниеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Эта игра называется 'Проверка счёта'! \n" +
                $"   - Готовы ли Вы бросить вызов самому себе и доказать остальным, насколько профессиональный Вы счетовод? \n" +
                $"   - А теперь по порядку. В данной игре у Вас есть возможность выбрать один из вариантов сложности игры:\n" +
                $"Легко - вопросов: 15, примеры в одно действие, времени на размышление - 60 с. \n" +
                $"Нормально - вопросов: 25, примеры в одно действие, времени на размышление - 45 с. \n" +
                $"Сложно - вопросов: 40, примеры в два действия, времени на размышление - 30 с. \n" +
                $"Очень сложно! (рекомендуется для профессионалов) - вопросов: 60, примеры в два действия, времени на размышление - 30 с. \n" +
                $"   - По ходу игры Вы будете набирать очки. Чем больше очков, тем больше шансов того, что вы получите достойную оценку!");
        }

        private void перемножениеСложныхЧиселToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Перемножение сложных чисел \n \n Мастерство счёта достигается не быстро и упорным трудом! Если Вы хотите очень хорошо считать в режимах 'Нормально' или 'Сложно', то я расскажу о быстрой технике \n" +
                $"перемножения сложных чисел. \n" +
                $"Пусть нам дано: 43 * 26. Сходу такое сосчитать сложно, но попробуйте это представить как 43 * (30 - 4) = (43 * 3) * 10 - 43 * 4 = 129 * 10 - 172 = 1290 - 172 = 1122! \n" +
                $"Если постараться, то ответ можно получить за несколько секунд!");
        }

        bool table = false;

        private void таблицаУмноженияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!table)
            {
                table = true;

                label7.Visible = true;
                label8.Visible = true;
                label9.Visible = true;
                label10.Visible = true;
                label11.Visible = true;
                label12.Visible = true;
                label13.Visible = true;
                label14.Visible = true;
                label15.Visible = true;
            }

            else
            {
                table = false;

                label7.Visible = false;
                label8.Visible = false;
                label9.Visible = false;
                label10.Visible = false;
                label11.Visible = false;
                label12.Visible = false;
                label13.Visible = false;
                label14.Visible = false;
                label15.Visible = false;
            }



        }

        bool endless = false;

        private void за5МинутToolStripMenuItem_Click(object sender, EventArgs e)
        {
            score = 0;

            if (PlayersList.Text == "")
            {
                MessageBox.Show("Игрок не был указан!");
                return;
            }

            PlayerName = PlayersList.Text;

            easy = false;
            normal = false;
            hard = false;
            extra = false;
            endless = true;

            label2.Text = "300";
            time = 300;

            label5.Text = "0";
            label1.Visible = true;
            label2.Visible = true;
            label5.Visible = true;
            label6.Visible = true;

            button1.Visible = true;

            textBox1.Visible = true;

            label3.Visible = false;
            label4.Visible = false;

            PlayerTextBox.Visible = false;
            PlayersList.Visible = false;
            AddNewPlayer.Visible = false;
            ChoisedPlayer.Visible = false;

            timer1.Start();

            Random rand = new Random();

            int tchislo_1 = rand.Next(-50, 51);
            int tchislo_2 = rand.Next(-50, 51);
            int tchislo_3 = rand.Next(-50, 51);

            char[] operations = new char[3] { '+', '-', '*' };

            char znak_1 = operations[rand.Next(operations.Length)];
            char znak_2 = operations[rand.Next(operations.Length - 1)];
            label6.Text = $"{tchislo_1} {znak_1} {tchislo_2} {znak_2} {tchislo_3}?";

            correctAnswer = CalculateAnswerModified(tchislo_1, tchislo_2, tchislo_3, znak_1, znak_2);
        }

        private void AddNewPlayer_Click(object sender, EventArgs e)
        {
            if (PlayerTextBox.Text == "")
            {
                MessageBox.Show("Имя игрока не может быть пустым!");
                return;
            }

            if (PlayerTextBox.Text.Length < 3 || PlayerTextBox.Text.Length > 24)
            {
                MessageBox.Show("Имя игрока должно содержать от 3 до 24 символов!");
                return;
            }
            
            for (int i = 0; i < PlayersList.Items.Count; i++)
            {
                if (PlayerTextBox.Text == PlayersList.Items[i].ToString())
                {
                    MessageBox.Show("Игрок с данным названием уже существует...");
                    return;
                }
            }

            PlayersList.Items.Add(PlayerTextBox.Text);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StreamWriter sw = new StreamWriter("Игроки.txt");

            for (int i = 0; i < PlayersList.Items.Count; i++)
            {
                sw.WriteLine(PlayersList.Items[i]);
            }

            sw.Close();
        }

        private void BestPlayers_Click(object sender, EventArgs e)
        {
            EnterName Ent = new EnterName();
            Ent.Show();
        }
    }
}
