using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PensionUniversidad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //Declaracion de variables
            double pension, rebaja=0, promedio, pensionActual, nuevapension;
            string categoria;

            //ENTRADA
            pension = Convert.ToDouble(txtPension.Text);
            promedio = Convert.ToDouble(txtPromedio.Text);

            //PROCESO

            //Categoria
            if (pension == 550)
            {
                categoria = "A";
            }
            else if (pension == 500)
            {
                categoria = "B";
            }
            else if (pension == 460)
            {
                categoria = "C";
            }
            else if (pension == 400)
            {
                categoria = "D";
            }
            else
            {
                categoria = "No definida";
            }

            //Descuento
            if (promedio >= 0 && promedio <= 13.99)
            {
                rebaja = 0;

            }
            else if (promedio >= 14.00 && promedio <= 15.99)
            {
                rebaja = 10;
            }
            else if (promedio >= 16.00 && promedio <= 17.99)
            {
                rebaja = 12;
            }
            else if (promedio >= 18.00 && promedio <= 20.00)
            {
                rebaja = 15;
            }

            pensionActual = pension - (pension * rebaja / 100);

            //SALIDA


            txtR.Text = "La pensión tiene una rebaja de: %" + rebaja.ToString() + "\n" +
                        "La categoría es: " + categoria + "\n" +
                        "La pensión actual es: S/" + pensionActual.ToString("F2");



















        }

        private void txtR_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
