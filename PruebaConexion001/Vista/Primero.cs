using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PruebaConexion001.Vista
{
    public partial class Primero : Form
    {
        private Clases.Clase objetoConexion;

        public Primero()
        {
            InitializeComponent();
            objetoConexion = new Clases.Clase();
            objetoConexion.establecerConection();
            CargarDatosHumedad();
        }

        private void CargarDatosHumedad()
        {
            try
            {
                DataTable datosHumedad = objetoConexion.ObtenerUsuarios();
                dataGridView1.DataSource = datosHumedad;

                // Opcional: Configurar el DataGridView
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Opcional: Formatear columnas
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["FechaHora"].HeaderText = "Fecha y Hora";
                    dataGridView1.Columns["HumedadSuelo"].HeaderText = "Humedad del Suelo";
                    dataGridView1.Columns["Estado"].HeaderText = "Estado";
                    dataGridView1.Columns["ModoRiego"].HeaderText = "Modo de Riego";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos de humedad: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Puedes agregar funcionalidad al hacer clic en una celda si lo necesitas
        }

        // Botón para actualizar los datos
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatosHumedad();
        }

        // Botón para limpiar datos históricos (opcional)
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("¿Está seguro de que desea limpiar el historial de humedad?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Aquí puedes agregar código para limpiar la tabla si lo necesitas
                    MessageBox.Show("Función de limpieza no implementada aún.",
                                  "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Primero_Load(object sender, EventArgs e)
        {

        }
    }
}
