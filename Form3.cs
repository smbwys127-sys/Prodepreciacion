using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Depreciacion
{
    public partial class Form3 : Form
    {

        public decimal Valor { get; set; }
        public decimal ValorResidual { get; set; }
        public int VidaUtil { get; set; }
        public DateTime Fecha_Ad { get; set; }

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                // Cálculo
                decimal depreciacionAnual = (Valor - ValorResidual) / VidaUtil;
                decimal depreciacionMensual = depreciacionAnual / 12;
                decimal depreciacionDiaria = depreciacionAnual / 365;

                // Show
                Depanual.Text = depreciacionAnual.ToString("N2");
                depmensual.Text = depreciacionMensual.ToString("N2");
                depdiaria.Text = depreciacionDiaria.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular depreciación: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fecha1 = Fecha_Ad;      // Fecha de adquisición
                DateTime fecha2 = dateTimePicker1.Value; // Fecha seleccionada

                if (fecha1 > fecha2)
                {
                    DateTime temp = fecha1;
                    fecha1 = fecha2;
                    fecha2 = temp;
                }

                int años = fecha2.Year - fecha1.Year;
                int meses = fecha2.Month - fecha1.Month;
                int dias = fecha2.Day - fecha1.Day;

                if (dias < 0)
                {
                    meses--;
                    dias += DateTime.DaysInMonth(fecha2.AddMonths(-1).Year, fecha2.AddMonths(-1).Month);
                }

                if (meses < 0)
                {
                    años--;
                    meses += 12;
                }

                // Tomar las depreciaciones ya calculadas en Form3_Load
                decimal depreciacionAnual = decimal.Parse(Depanual.Text);
                decimal depreciacionMensual = decimal.Parse(depmensual.Text);
                decimal depreciacionDiaria = decimal.Parse(depdiaria.Text);

                // Calcular depreciación acumulada
                decimal totalDepreciacion = (años * depreciacionAnual) +
                                            (meses * depreciacionMensual) +
                                            (dias * depreciacionDiaria);

                decimal valorlibros = Valor - totalDepreciacion;

                // Mostrar en la textbox
                textBox3.Text = totalDepreciacion.ToString("N2");
                textBox1.Text = valorlibros.ToString("N2");


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular depreciación acumulada: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

