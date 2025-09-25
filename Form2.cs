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
    public partial class Informacion : Form
    {
        SqlConnection objeto = new SqlConnection("Data Source=mihaortiz\\SQLEXPRESS;Initial Catalog=DPCC;Integrated Security=True;TrustServerCertificate=True");

        public bool ModoEdicion { get; set; } = false; 
        public string NombreActivo { get; set; } 

        public string Nombre { get; set; }
        public string Tipo_Activo { get; set; }
        public DateTime Fecha_Ad { get; set; }
        public decimal Valor { get; set; }
        public string Vida_Util { get; set; }
        public decimal Valor_Res { get; set; }
        public string Ubicacion { get; set; }
        public string Comentarios { get; set; }
        public int IdActivo { get; set; }

        public Informacion()
        {
            InitializeComponent();

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'dPCCDataSet2.ACTIVOS' Puede moverla o quitarla según sea necesario.
            this.aCTIVOSTableAdapter1.Fill(this.dPCCDataSet2.ACTIVOS);
            // TODO: esta línea de código carga datos en la tabla 'dPCCDataSet2.ACTIVOS' Puede moverla o quitarla según sea necesario.
            this.aCTIVOSTableAdapter1.Fill(this.dPCCDataSet2.ACTIVOS);

            if (ModoEdicion)
            {
                // Solo carga datos de la BD si es edición
                this.aCTIVOSTableAdapter1.Fill(this.dPCCDataSet2.ACTIVOS);
            }
            else
            {
                LimpiarFormulario();
            }

        {
            if (ModoEdicion)
            {
                nombreTextBox.Text = Nombre;
                tipo_ActivoTextBox.Text = Tipo_Activo;
                fecha_AdDateTimePicker.Value = Fecha_Ad;
                valorTextBox.Text = Valor.ToString();
                vida_UtilTextBox.Text = Vida_Util;
                ubicacionTextBox.Text = Ubicacion;
                comentariosTextBox.Text = Comentarios;
                }
        }

        }

        public void LimpiarFormulario()
        {
            foreach (Control c in this.Controls)
            {
                if (c is System.Windows.Forms.TextBox) ((System.Windows.Forms.TextBox)c).Clear();
                else if (c is CheckBox) ((CheckBox)c).Checked = false;
                else if (c.HasChildren) LimpiarFormularioRecursivo(c);
            }
        }

        private void LimpiarFormularioRecursivo(Control control)
        {
            foreach (Control c in control.Controls)
            {
                if (c is System.Windows.Forms.TextBox) ((System.Windows.Forms.TextBox)c).Clear();
                else if (c is CheckBox) ((CheckBox)c).Checked = false;
                else if (c.HasChildren) LimpiarFormularioRecursivo(c);
            }
        }


        private void activoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {

        }

        private void activoBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            objeto.Open();

            // calcular valor residual automáticamente (1% del valor de adquisición)
            decimal valorAdq = 0;
            decimal.TryParse(valorTextBox.Text, out valorAdq);
            decimal valorRes = valorAdq * 0.01m;

            // permitir comentarios vacíos → si está vacío, usar NULL
            string comentarios = string.IsNullOrWhiteSpace(comentariosTextBox.Text)
                ? "NULL"
                : "'" + comentariosTextBox.Text.Replace("'", "''") + "'";


            string sql = "INSERT INTO ACTIVOS (Nombre, Tipo_Activo, Fecha_Ad, Valor, Vida_Util, Valor_Res, Ubicacion, Comentarios) VALUES (" +
                         "'" + nombreTextBox.Text.Replace("'", "''") + "', " +
                         "'" + tipo_ActivoTextBox.Text.Replace("'", "''") + "', " +
                         "'" + fecha_AdDateTimePicker.Value.ToString("yyyy-MM-dd") + "', " +
                         valorAdq + ", " +
                         "'" + vida_UtilTextBox.Text.Replace("'", "''") + "', " +
                         valorRes + ", " +
                         "'" + ubicacionTextBox.Text.Replace("'", "''") + "', " +
                         comentarios + ")";

            SqlCommand comando = new SqlCommand(sql, objeto);
            comando.ExecuteNonQuery();

            MessageBox.Show("El registro se ha insertado correctamente");

            // refrescar el Form1
            if (Application.OpenForms["Form1"] is Form1 f1)
            {
                f1.CargarDatos();
            }

            this.Close();
        }

     

        private void button2_Click(object sender, EventArgs e)
        {
            objeto.Open();

            // calcular valor residual automáticamente (1% del valor de adquisición)
            decimal valorAdq = 0;
            decimal.TryParse(valorTextBox.Text, out valorAdq);
            decimal valorRes = valorAdq * 0.01m;

            // permitir comentarios vacíos → si está vacío, usar NULL
            string comentarios = string.IsNullOrWhiteSpace(comentariosTextBox.Text)
                ? "NULL"
                : "'" + comentariosTextBox.Text.Replace("'", "''") + "'";


            string sql = "UPDATE ACTIVOS SET " +
                         "Nombre = '" + nombreTextBox.Text + "', " +
                         "Tipo_Activo = '" + tipo_ActivoTextBox.Text + "', " +
                         "Fecha_Ad = '" + fecha_AdDateTimePicker.Text + "', " +
                         "Valor = " + valorTextBox.Text + ", " +
                         "Vida_Util = '" + vida_UtilTextBox.Text + "', " +
                         "Ubicacion = '" + ubicacionTextBox.Text + "', " +
                         "Comentarios = '" + comentariosTextBox.Text + "' " +
                         "WHERE IdActivo = " + IdActivo;


            SqlCommand comando = new SqlCommand(sql, objeto);
            comando.ExecuteNonQuery();

            MessageBox.Show("Los datos se han actualizado correctamente");

            // refrescar el form1
            if (Application.OpenForms["Form1"] is Form1 f1)
            {
                f1.CargarDatos();
            }

            this.Close();


        }
    }
}

