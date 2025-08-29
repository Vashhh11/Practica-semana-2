using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1: Form
    {
        string operador = "";
        double num1 = 0;
        double num2 = 0;
        double memoria = 0;
        bool nuevaOperacion = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click_1(object sender, EventArgs e)
        {
            if (txtResultado.TextLength == 1) txtResultado.Text = "0";
            else txtResultado.Text = txtResultado.Text.Substring(0,txtResultado.Text.Length - 1 );
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0") txtResultado.Text = "";
            txtResultado.Text = txtResultado.Text + "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "0")
                txtResultado.Text = "0";
            else
                txtResultado.Text += "0";
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            txtResultado.Text = txtResultado.Text = ",";
        }

        private void btnSuma_Click_2(object sender, EventArgs e)
        {
            operador = "+";
            num1 = Convert.ToDouble(txtResultado.Text);
            txtResultado.Text = "0";
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            operador = "-";
            num1 = Convert.ToDouble(txtResultado.Text);
            txtResultado.Text = "0";
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            operador = "*";
            num1 = Convert.ToDouble(txtResultado.Text);
            txtResultado.Text = "0";
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            operador = "/";
            num1 = Convert.ToDouble(txtResultado.Text);
            txtResultado.Text = "0";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDouble(txtResultado.Text);

            switch (operador)
            {
                case "+":
                    txtResultado.Text = $"{num1 + num2}";
                    break;

                case "-":
                    txtResultado.Text = $"{num1 - num2}";
                    break;

                case "*":
                    txtResultado.Text = $"{num1 * num2}";
                    break;

                case "/":
                    txtResultado.Text = $"{num1 / num2}";
                    break;

                case "^": 
                    txtResultado.Text = Math.Pow(num1, num2).ToString();
                    break;
                
            }

        }

        private void btnMmas_Click(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            memoria += num;
        }

        private void btnMmenos_Click(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            memoria -= num;
        }
        private void btnMC_Click(object sender, EventArgs e)
        {
            memoria = 0;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            txtResultado.Text = memoria.ToString();

        }

        private void btnExponente_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(txtResultado.Text); 
            operador = "^";                            
            nuevaOperacion = true;
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            txtResultado.Text = Math.Sqrt(num).ToString();
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            txtResultado.Text = Math.PI.ToString();

        }

        private void btnLogaritmo_Click(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            txtResultado.Text = Math.Log10(num).ToString();
        }

        private void btnPotencial_Click(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            txtResultado.Text = Math.Exp(num).ToString();

        }

        private void btnInvertir_Click(object sender, EventArgs e)
        {

        }

        private void btnFactorial_Click(object sender, EventArgs e)
        {
            int n = int.Parse(txtResultado.Text);
            long fact = 1;
            for (int i = 1; i <= n; i++)
                fact *= i;

            txtResultado.Text = fact.ToString();
        }

        private void btnPorcentaje_Click(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            txtResultado.Text = (num / 100).ToString();
        }

        private void btnInvertir_Click_1(object sender, EventArgs e)
        {
            double num = double.Parse(txtResultado.Text);
            txtResultado.Text = (1 / num).ToString();
        }
    }
}
