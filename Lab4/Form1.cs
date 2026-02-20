using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Пустой метод
        }

        private void Calculate()
        {
            if (listBox1.SelectedIndex == -1)
                return;

            if (!double.TryParse(textBox1.Text, out double x))
            {
                MessageBox.Show("Введите корректное число!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double result = 0;
            string selectedFunction = listBox1.SelectedItem.ToString();

            switch (selectedFunction)
            {
                case "Тангенс":
                    result = Math.Tan(x);
                    break;
                case "Синус":
                    result = Math.Sin(x);
                    break;
                case "Логарифм":
                    if (x > 0)
                        result = Math.Log(x);
                    else
                    {
                        MessageBox.Show("Логарифм определён только для x > 0!", "Ошибка",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
            }

            textBox2.Text = result.ToString("F4");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            sCalculate();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}