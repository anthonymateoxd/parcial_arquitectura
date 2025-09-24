using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace PruebaConexion001
{
    public partial class Form1 : Form
    {
        System.IO.Ports.SerialPort Arduino;
        private DataTable tablaLecturas;

        private Clases.Clase objetoConexion;
        public Form1()
        {
            InitializeComponent();

            // Configurar puerto serie
            Arduino = new System.IO.Ports.SerialPort();
            Arduino.PortName = "COM6";
            Arduino.BaudRate = 9600;
            Arduino.DataReceived += Arduino_DataReceived; // Capturar datos cuando llegan
            Arduino.Open();

            // Conexión SQL
            objetoConexion = new Clases.Clase();
            objetoConexion.establecerConection();

            // Crear tabla en memoria para mostrar lecturas en dataGridView2
            tablaLecturas = new DataTable();
            tablaLecturas.Columns.Add("Humedad Suelo");
            tablaLecturas.Columns.Add("Temperatura");
            tablaLecturas.Columns.Add("Humedad Aire");
            tablaLecturas.Columns.Add("Luz");

            dataGridView2.DataSource = tablaLecturas;

        }
        private void Arduino_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = Arduino.ReadLine(); // Leer línea del Arduino
                this.Invoke(new Action(() =>
                {
                    ProcesarLectura(data);
                }));
            }
            catch { }
        }

        private void ProcesarLectura(string data)
        {
            try
            {
                // Verificar si la línea contiene el formato esperado
                if (data.Contains("HumedadSuelo:") && data.Contains(";Temp:") &&
                    data.Contains(";HumedadAire:") && data.Contains(";Luz:"))
                {
                    string[] partes = data.Split(';');

                    string humedadSuelo = "";
                    string temp = "";
                    string humedadAire = "";
                    string luz = "";

                    foreach (var parte in partes)
                    {
                        if (parte.StartsWith("HumedadSuelo:"))
                            humedadSuelo = parte.Split(':')[1];
                        else if (parte.StartsWith("Temp:"))
                            temp = parte.Split(':')[1];
                        else if (parte.StartsWith("HumedadAire:"))
                            humedadAire = parte.Split(':')[1];
                        else if (parte.StartsWith("Luz:"))
                            luz = parte.Split(':')[1];
                    }

                    // Agregar fila nueva con los valores
                    tablaLecturas.Rows.Add(humedadSuelo, temp, humedadAire, luz);

                    // Mantener máximo 20 filas para no saturar
                    if (tablaLecturas.Rows.Count > 20)
                        tablaLecturas.Rows.RemoveAt(0);

                    // INSERTAR AUTOMÁTICAMENTE EN LA BASE DE DATOS
                    InsertarLecturaEnBaseDeDatos(humedadSuelo, temp, humedadAire, luz);
                }
            }
            catch (Exception ex)
            {
                // Opcional: registrar el error
                Console.WriteLine("Error procesando lectura: " + ex.Message);
            }
        }

        // NUEVO MÉTODO PARA INSERTAR EN LA BASE DE DATOS
        private void InsertarLecturaEnBaseDeDatos(string humedadSueloStr, string tempStr, string humedadAireStr, string luzStr)
        {
            try
            {
                // Convertir los valores a los tipos correctos
                int humedadSuelo = int.Parse(humedadSueloStr);
                float temperatura = float.Parse(tempStr);
                float humedadAire = float.Parse(humedadAireStr);
                int luz = int.Parse(luzStr);

                // Valores por defecto (puedes ajustarlos según tu lógica)
                string modoRiego = "Automático"; // o "Manual" según tu aplicación
                bool estadoRiego = false; // o true según tu lógica

                // Llamar al método de inserción
                objetoConexion.InsertarLecturaAutomatica(humedadSuelo, temperatura, humedadAire, luz, modoRiego, estadoRiego);

                Console.WriteLine("Datos enviados a la base de datos correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar en base de datos: " + ex.Message);
            }
        }

        // You can keep or remove this button click if you don't need it anymore
        private void button1_Click(object sender, EventArgs e)
        {

            // Get data and display it
            DataTable usuarios = objetoConexion.ObtenerUsuarios();

            // Display in a DataGridView (add one to your form named dataGridView1)
            dataGridView1.DataSource = usuarios;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            if (e.RowIndex >= 0) // evitar encabezados
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            }

        }

  
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable todosLosDatos = objetoConexion.ObtenerTodasLasLecturas();
                DataTable tablaLuz = todosLosDatos.DefaultView.ToTable(false, "LuzAmbiente", "FechaHora");
                dataGridView4.DataSource = tablaLuz;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar luz: " + ex.Message);
            }
        }

        private void humedad_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable todosLosDatos = objetoConexion.ObtenerTodasLasLecturas();
                DataTable tablaHumedad = todosLosDatos.DefaultView.ToTable(false, "HumedadSuelo", "FechaHora");
                dataGridView5.DataSource = tablaHumedad;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar humedad: " + ex.Message);
            }
        }

        private void temperatura_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable todosLosDatos = objetoConexion.ObtenerTodasLasLecturas();
                DataTable tablaTemperatura = todosLosDatos.DefaultView.ToTable(false, "Temperatura", "FechaHora");
                dataGridView3.DataSource = tablaTemperatura;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar temperatura: " + ex.Message);
            }
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
