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
    public partial class Form1 : Form
    {
        SqlConnection objeto = new SqlConnection("Data Source=mihaortiz\\SQLEXPRESS;Initial Catalog=DPCC;Integrated Security=True;TrustServerCertificate=True");

        public bool ModoEdicion { get; set; } = false;
        public string NombreActivo { get; set; }

        public static DateTime FechaGlobal;

      
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Informacion f2 = new Informacion();
            f2.ModoEdicion = false; // Abrir limpio

            f2.WindowState = FormWindowState.Normal;
            f2.StartPosition = FormStartPosition.CenterScreen;

            f2.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Verificar que haya una fila seleccionada
            if (aCTIVOSDataGridView.CurrentRow != null)
            {
                // Crear instancia de Form2
                Informacion f2 = new Informacion();


                var fila = aCTIVOSDataGridView.CurrentRow;

                f2.Nombre = fila.Cells[0].Value.ToString();
                f2.Tipo_Activo = fila.Cells[1].Value.ToString();
                f2.Fecha_Ad = Convert.ToDateTime(fila.Cells[2].Value);
                f2.Valor = Convert.ToDecimal(fila.Cells[3].Value);
                f2.Vida_Util = fila.Cells[4].Value.ToString();
                f2.Valor_Res = Convert.ToDecimal(fila.Cells[5].Value);
                f2.Ubicacion = fila.Cells[6].Value.ToString();
                f2.Comentarios = fila.Cells[7].Value.ToString();
                f2.IdActivo = Convert.ToInt32(fila.Cells[8].Value);

                // Configuración de ventana
                f2.ModoEdicion = true;
                f2.WindowState = FormWindowState.Normal;
                f2.StartPosition = FormStartPosition.CenterScreen;

                f2.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seleccione un registro de la tabla primero.");
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Verificar que se haya seleccionado una fila
            if (aCTIVOSDataGridView.CurrentRow != null)
            {
                var fila = aCTIVOSDataGridView.CurrentRow;
                int idAEliminar = Convert.ToInt32(fila.Cells[8].Value); // IdActivo en columna 8

                // Confirmar eliminación
                var resultado = MessageBox.Show(
                    "¿Seguro que desea eliminar este registro?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultado == DialogResult.Yes)
                {
                    try
                    {
                        objeto.Open(); // tu conexión SqlConnection

                        string sql = "DELETE FROM ACTIVOS WHERE IdActivo = @Id";
                        SqlCommand comando = new SqlCommand(sql, objeto);
                        comando.Parameters.AddWithValue("@Id", idAEliminar);
                        comando.ExecuteNonQuery();

                        MessageBox.Show("El registro se ha eliminado correctamente");

                        // Refrescar el DataGridView
                        CargarDatos(); // suponiendo que este método recarga los datos
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                    }
                    finally
                    {
                        objeto.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ningún registro para eliminar.");
            }
        }

     

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'dPCCDataSet2.ACTIVOS' Puede moverla o quitarla según sea necesario.
            this.aCTIVOSTableAdapter1.Fill(this.dPCCDataSet2.ACTIVOS);
            // TODO: esta línea de código carga datos en la tabla 'dPCCDataSet1.ACTIVOS' Puede moverla o quitarla según sea necesario.
        }


        public void CargarDatos()
        {
            this.aCTIVOSTableAdapter1.Fill(this.dPCCDataSet2.ACTIVOS);
            aCTIVOSDataGridView.Update();
            aCTIVOSDataGridView.Refresh();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (aCTIVOSDataGridView.CurrentRow != null)
            {
                var fila = aCTIVOSDataGridView.CurrentRow;

                Form3 f3 = new Form3();
                f3.Valor = Convert.ToDecimal(fila.Cells[3].Value);
                f3.VidaUtil = int.Parse(fila.Cells[4].Value.ToString());
                f3.ValorResidual = Convert.ToDecimal(fila.Cells[5].Value);
                f3.Fecha_Ad = Convert.ToDateTime(fila.Cells[2].Value);  // 👈 AQUÍ PASAMOS LA FECHA

                f3.WindowState = FormWindowState.Normal;
                f3.StartPosition = FormStartPosition.CenterScreen;

                f3.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seleccione un activo para calcular su depreciación.");
            }
        }

    }
}

