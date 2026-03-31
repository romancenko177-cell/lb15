using System;
using System.Windows.Forms;

namespace labb15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x;
            double result;

            try
            {
                x = Convert.ToDouble(textBox1.Text);

                if (Math.Sin(3 * x) == 0)
                {
                    MessageBox.Show("Помилка: ctg(3x) не існує");
                    return;
                }

                if (Math.Cos(x) <= 0)
                {
                    MessageBox.Show("Помилка: ln(cos x) не існує");
                    return;
                }

                if (Math.Log(1 + x * x) == 0)
                {
                    MessageBox.Show("Помилка: знаменник дорівнює нулю");
                    return;
                }

                result = 2 * (Math.Cos(3 * x) / Math.Sin(3 * x))
                       - Math.Log(Math.Cos(x)) / Math.Log(1 + x * x);

                label2.Text = "Результат: " + result.ToString("F4");
            }
            catch
            {
                MessageBox.Show("Помилка вводу");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double a, b;

            try
            {
                a = Convert.ToDouble(textBox2.Text);
                b = Convert.ToDouble(textBox3.Text);

                double ar = (Math.Pow(a, 3) + Math.Pow(b, 3)) / 2;
                double geo = Math.Sqrt(Math.Abs(a) * Math.Abs(b));

                label5.Text = $"Результат: Aр={ar:F2}, Гео={geo:F2}";
            }
            catch
            {
                MessageBox.Show("Помилка вводу");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int n, m;

            try
            {
                n = Convert.ToInt32(textBox4.Text);
                m = Convert.ToInt32(textBox5.Text);

                if (n < 1000 || n > 9999)
                {
                    MessageBox.Show("N має бути чотиризначним");
                    return;
                }

                if (m < 0 || m > 9)
                {
                    MessageBox.Show("M має бути цифрою (0-9)");
                    return;
                }

                bool found = false;
                int temp = n;

                while (temp > 0)
                {
                    if (temp % 10 == m)
                    {
                        found = true;
                        break;
                    }
                    temp /= 10;
                }

                label8.Text = "Результат: " + found;
            }
            catch
            {
                MessageBox.Show("Помилка вводу");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                double x1 = Convert.ToDouble(textBox6.Text);
                double y1 = Convert.ToDouble(textBox7.Text);
                double x2 = Convert.ToDouble(textBox8.Text);
                double y2 = Convert.ToDouble(textBox9.Text);
                double x3 = Convert.ToDouble(textBox10.Text);
                double y3 = Convert.ToDouble(textBox11.Text);
                double x4 = Convert.ToDouble(textBox12.Text);
                double y4 = Convert.ToDouble(textBox13.Text);

                bool ok =
                    (x1 + x3 == x2 + x4 && y1 + y3 == y2 + y4) ||
                    (x1 + x2 == x3 + x4 && y1 + y2 == y3 + y4) ||
                    (x1 + x4 == x2 + x3 && y1 + y4 == y2 + y3);

                label9.Text = ok ? "Паралелограм" : "Не паралелограм";
            }
            catch
            {
                MessageBox.Show("Помилка вводу");
            }
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(textBox14.Text);

                int min = 9;
                int temp = n;

                while (temp > 0)
                {
                    int d = temp % 10;
                    if (d < min) min = d;
                    temp /= 10;
                }
                int count = 0;
                temp = n;

                while (temp > 0)
                {
                    if (temp % 10 == min) count++;
                    temp /= 10;
                }

                label19.Text = "Кількість: " + count;
            }
            catch
            {
                MessageBox.Show("Помилка вводу");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                string[] arr = textBox15.Text.Split(' ');

                double p1 = 1;
                double p2 = 1;

                bool hasNeg = false;
                bool hasPos = false;

                foreach (var s in arr)
                {
                    double a = Convert.ToDouble(s);

                    if (a < 0)
                    {
                        p1 *= a;
                        hasNeg = true;
                    }
                    else if (a > 0)
                    {
                        p2 *= a;
                        hasPos = true;
                    }
                }

                if (!hasNeg) p1 = 0;
                if (!hasPos) p2 = 0;

                string result;

                if (Math.Abs(p1) > Math.Abs(p2))
                    result = "P1 більше";
                else if (Math.Abs(p2) > Math.Abs(p1))
                    result = "P2 більше";
                else
                    result = "Рівні";

                label21.Text = $"P1={p1}, P2={p2} → {result}";
            }
            catch
            {
                MessageBox.Show("Помилка вводу");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                string text = textBox16.Text;
                string word = textBox17.Text;

                int count = 0;

                string[] words = text.Split(' ');

                foreach (var w in words)
                {
                    if (w == word)
                        count++;
                }

                label24.Text = "Кількість: " + count;
            }
            catch
            {
                MessageBox.Show("Помилка");
            }
        }
    }
    }
