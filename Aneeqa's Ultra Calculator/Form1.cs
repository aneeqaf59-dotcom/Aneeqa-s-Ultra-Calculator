using System;
using System.Windows.Forms;

namespace Aneeqa_s_Ultra_Calculator
{
    public partial class Form1 : Form
    {
        // variables to store the first number, operator, and input state
        double firstNumber = 0;
        string currentOperator = "";
        bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
        }

        // this runs when the form loads - required to avoid designer errors
        private void Form1_Load(object sender, EventArgs e)
        {
            // nothing needed here, just stops the error
        }

        // -----------------------------------------------
        // NUMBER BUTTONS
        // -----------------------------------------------

        private void button5_Click(object sender, EventArgs e)   // number 1
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "1";
        }

        private void button9_Click(object sender, EventArgs e)   // number 2
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "2";
        }

        private void button13_Click(object sender, EventArgs e)  // number 3
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "3";
        }

        private void button28_Click(object sender, EventArgs e)  // number 4
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "4";
        }

        private void button10_Click(object sender, EventArgs e)  // number 5
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "5";
        }

        private void button14_Click(object sender, EventArgs e)  // number 6
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)   // number 7
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "7";
        }

        private void button11_Click(object sender, EventArgs e)  // number 8
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "8";
        }

        private void button15_Click(object sender, EventArgs e)  // number 9
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            textBox1.Text += "9";
        }

        private void button16_Click(object sender, EventArgs e)  // number 0
        {
            if (isNewNumber) { textBox1.Text = ""; isNewNumber = false; }
            if (textBox1.Text != "0" && textBox1.Text != "")
                textBox1.Text += "0";
            else if (textBox1.Text == "")
                textBox1.Text = "0";
        }

        // -----------------------------------------------
        // DOT BUTTON - decimal support
        // -----------------------------------------------

        private void button33_Click(object sender, EventArgs e)  // dot (.)
        {
            if (isNewNumber) { textBox1.Text = "0"; isNewNumber = false; }
            if (!textBox1.Text.Contains("."))
                textBox1.Text += ".";
        }

        // -----------------------------------------------
        // CLEAR BUTTON
        // -----------------------------------------------

        private void button1_Click(object sender, EventArgs e)   // C (clear all)
        {
            textBox1.Text = "0";
            firstNumber = 0;
            currentOperator = "";
            isNewNumber = true;
        }

        // -----------------------------------------------
        // BACKSPACE BUTTON
        // -----------------------------------------------

        private void button21_Click(object sender, EventArgs e)  // backspace
        {
            if (textBox1.Text.Length > 1)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
            else
            {
                // only one character left so just reset to 0
                textBox1.Text = "0";
                isNewNumber = true;
            }
        }

        // -----------------------------------------------
        // OPERATOR BUTTONS - save first number and operator
        // -----------------------------------------------

        private void button4_Click(object sender, EventArgs e)   // division
        {
            firstNumber = double.Parse(textBox1.Text);
            currentOperator = "/";
            isNewNumber = true;
        }

        private void button17_Click(object sender, EventArgs e)  // multiplication
        {
            firstNumber = double.Parse(textBox1.Text);
            currentOperator = "*";
            isNewNumber = true;
        }

        private void button18_Click(object sender, EventArgs e)  // subtraction
        {
            firstNumber = double.Parse(textBox1.Text);
            currentOperator = "-";
            isNewNumber = true;
        }

        private void button23_Click(object sender, EventArgs e)  // addition
        {
            firstNumber = double.Parse(textBox1.Text);
            currentOperator = "+";
            isNewNumber = true;
        }

        private void button2_Click(object sender, EventArgs e)   // modulus
        {
            firstNumber = double.Parse(textBox1.Text);
            currentOperator = "%";
            isNewNumber = true;
        }

        // -----------------------------------------------
        // SINGLE NUMBER OPERATIONS
        // -----------------------------------------------

        private void button19_Click(object sender, EventArgs e)  // square root
        {
            double num = double.Parse(textBox1.Text);
            if (num < 0)
            {
                MessageBox.Show("Error: Cannot square root a negative number!");
                textBox1.Text = "0";
            }
            else
            {
                double result = Math.Sqrt(num);
                textBox1.Text = result.ToString();
            }
            isNewNumber = true;
        }

        private void button20_Click(object sender, EventArgs e)  // square (x²)
        {
            double num = double.Parse(textBox1.Text);
            double result = Math.Pow(num, 2);
            textBox1.Text = result.ToString();
            isNewNumber = true;
        }

        private void button22_Click(object sender, EventArgs e)  // reciprocal (1/x)
        {
            double num = double.Parse(textBox1.Text);
            if (num == 0)
            {
                MessageBox.Show("Error: Cannot divide by zero!");
                textBox1.Text = "0";
            }
            else
            {
                double result = 1 / num;
                textBox1.Text = result.ToString();
            }
            isNewNumber = true;
        }

        // -----------------------------------------------
        // EQUALS BUTTON - does the final calculation
        // -----------------------------------------------

        private void button24_Click(object sender, EventArgs e)  // equals (=)
        {
            double secondNumber = double.Parse(textBox1.Text);
            double answer = 0;

            if (currentOperator == "+")
            {
                answer = firstNumber + secondNumber;
            }
            else if (currentOperator == "-")
            {
                answer = firstNumber - secondNumber;
            }
            else if (currentOperator == "*")
            {
                answer = firstNumber * secondNumber;
            }
            else if (currentOperator == "/")
            {
                if (secondNumber == 0)
                {
                    MessageBox.Show("Error: Cannot divide by zero!");
                    textBox1.Text = "0";
                    currentOperator = "";
                    isNewNumber = true;
                    return;
                }
                answer = firstNumber / secondNumber;
            }
            else if (currentOperator == "%")
            {
                if (secondNumber == 0)
                {
                    MessageBox.Show("Error: Cannot mod by zero!");
                    textBox1.Text = "0";
                    currentOperator = "";
                    isNewNumber = true;
                    return;
                }
                answer = firstNumber % secondNumber;
            }
            else
            {
                // no operator selected, do nothing
                return;
            }

            // display the answer and get ready for next calculation
            textBox1.Text = answer.ToString();
            currentOperator = "";
            isNewNumber = true;
        }
    }
}