using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorForm
{
    public partial class Form1 : Form
       
    {
        double num1, num2, answer;

        double FormatNumber(String input)
        {
            try
            {
                return Double.Parse(input);
            }
            catch (Exception) {
                MessageBox.Show("Please enter a valid number");
                return 0;
            }
        }

        void ResetForm()
        {             
            textBox1.Text = "";
            textBox2.Text = "";
            lblAnswer.Text = "0";
        }


        double AddNumbers(double a , double b)
        {
            return a + b;
        }

        double SubtractNumbers(double a , double b)
        {
            return a - b;
        }

        double MultiplyNumbers(double a, double b)
        {
            return a * b;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void FlashLabel_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           num1 = FormatNumber(textBox1.Text);
           num2 = FormatNumber(textBox2.Text);
            answer = AddNumbers(num1, num2);
            lblAnswer.Text = answer.ToString();


        }

        private void btnMutilply_Click(object sender, EventArgs e)
        {
            num1 = FormatNumber(textBox1.Text);
            num2 = FormatNumber(textBox2.Text);
            answer = MultiplyNumbers(num1, num2);
            lblAnswer.Text = answer.ToString();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();


        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            num1 = FormatNumber(textBox1.Text);
            num2 = FormatNumber(textBox2.Text);
            answer = SubtractNumbers(num1, num2);
            lblAnswer.Text = answer.ToString();

        }

        private void lblAnswer_Click(object sender, EventArgs e)
        {

        }
    }
}
