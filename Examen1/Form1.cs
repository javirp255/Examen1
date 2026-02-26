using System.Diagnostics;

namespace Examen1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double sueldoMensual = Convert.ToDouble(txtSueldoMensual.Text);
            double limiteInferior = 0.0;
            double excedente = 0.0;
            double cuotaFija = 0.0;
            double porcentaje = 0.0;
            double isr = 0.0;
            double sueldoNeto = 0.0;

            if (txtSueldoMensual.Text == "" || txtSueldoMensual.Text == "0")
            {
                MessageBox.Show("Por favor, ingrese un número valido, el sueldo debe de ser mayor a 0");      
            }
            else if (sueldoMensual > 0 || sueldoMensual < 746.05 )
            {
                limiteInferior = 0.01;
                cuotaFija = 0.00;
                porcentaje = 1.92/100;

                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString() );
            }
            else if(sueldoMensual > 746.04 || sueldoMensual < 6332.06)
            {
                limiteInferior = 746.05;
                cuotaFija = 14.32;
                porcentaje = 6.40/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if (sueldoMensual > 6332.05 || sueldoMensual < 1128.02)
            {
                limiteInferior = 6332.06;
                cuotaFija = 371.83;
                porcentaje = 10.88/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 1128.01 || sueldoMensual < 12935.83)
            {
                limiteInferior = 1128.02;
                cuotaFija = 893.63;
                porcentaje = 16.00/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 12935.82 || sueldoMensual < 15487.72)
            {
                limiteInferior = 12935.83;
                cuotaFija = 1318.26;
                porcentaje = 17.92/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 15487.71 || sueldoMensual < 31236.50)
            {
                limiteInferior = 15487.72;
                cuotaFija = 1972.12;
                porcentaje = 21.36/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 31236.49 || sueldoMensual < 49233.01)
            {
                limiteInferior = 31236.50;
                cuotaFija = 5850.76;
                porcentaje = 23.52/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 49233.02 || sueldoMensual < 93993.91)
            {
                limiteInferior = 49233.01;
                cuotaFija = 10837.02;
                porcentaje = 30.00/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 93993.92 || sueldoMensual < 125325.19)
            {
                limiteInferior = 93993.91;
                cuotaFija = 26177.04;
                porcentaje = 32.00/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());

            }
            else if(sueldoMensual > 125325.20 || sueldoMensual < 375975.62)
            {
                limiteInferior = 125325.19;
                cuotaFija = 38243.68;
                porcentaje = 34.00/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de: " + sueldoNeto.ToString());
            }
            else if(sueldoMensual > 375975.61)
            {
                limiteInferior = 375975.62;
                cuotaFija = 142119.38;
                porcentaje = 35.00/100;
                excedente = sueldoMensual - limiteInferior;
                isr = cuotaFija + (excedente * porcentaje);
                sueldoNeto = sueldoMensual - isr;
                MessageBox.Show("El ISR a pagar es: " + isr.ToString() + " y su sueldo neto es de:" + sueldoNeto.ToString());
            }
        }
    }
}
