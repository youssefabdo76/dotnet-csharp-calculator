using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        double num1, num2;
        string operation;


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            Button But = (Button)sender;

            if (But.Text == ".")
            {
                if (!textBox1.Text.Contains("."))
                {
                    textBox1.Text += But.Text;
                }
            }
            else
            {
                textBox1.Text += But.Text;
            }
        }

        // +
        private void button15_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            operation = "+";
            textBox1.Text = "";
        }

        // -
        private void button14_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            operation = "-";
            textBox1.Text = "";
        }

        // *
        private void button13_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            operation = "*";
            textBox1.Text = "";
        }

        // /
        private void button12_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            operation = "/";
            textBox1.Text = "";
        }

        
        private void button16_Click(object sender, EventArgs e)
        {
            num2 = double.Parse(textBox1.Text);

            switch (operation)
            {
                case "+":
                    textBox1.Text = (num1 + num2).ToString();
                    break;

                case "-":
                    textBox1.Text = (num1 - num2).ToString();
                    break;

                case "*":
                    textBox1.Text = (num1 * num2).ToString();
                    break;

                case "/":
                    if (num2 != 0)
                    {
                        textBox1.Text = (num1 / num2).ToString();
                    }
                    else
                    {
                        textBox1.Text = "Error";
                    }
                    break;
            }
        }

       
        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }
    }
}

