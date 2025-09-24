using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data.Common;
using System.Windows.Forms;
using System.Data;

namespace PruebaConexion001.Clases
{
    class Clase
    {
        private SqlConnection con = new SqlConnection();

        static string servidor = "localhost";
        static string db = "parcial_2_arduino";
        static string usuario = "antho";
        static string password = "123456";
        static string puerto = "51702";
            
        string cadenaConexion = $"Data Source={servidor},{puerto};" +
                               $"User ID={usuario};" +
                               $"Password={password};" +
                               $"Initial Catalog={db};" +
                               "Persist Security Info=True;" +
                               "Encrypt=False;" +
                               "TrustServerCertificate=True;";


        public SqlConnection establecerConection()
        {
            try
            {
                con.ConnectionString = cadenaConexion;
                con.Open();
                MessageBox.Show("Se conectó exitosamente");
            }
            catch (SqlException e)
            {
                MessageBox.Show("No se pudo conectar con la base de datos\n\n" + e.Message);
            }

            return con;
        }

        public DataTable ObtenerUsuarios()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM LecturasSensores", con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener usuarios: " + ex.Message);
            }
            return dt;
        }

        // MÉTODO NUEVO: Insertar automáticamente en LecturasSensores
        public void InsertarLecturaAutomatica(int humedadSuelo, float temperatura, float humedadAire, int luz, string modoRiego, bool estadoRiego)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = @"INSERT INTO LecturasSensores 
                               (HumedadSuelo, Temperatura, HumedadAire, LuzAmbiente, ModoRiego, EstadoRiego) 
                               VALUES (@HumedadSuelo, @Temperatura, @HumedadAire, @Luz, @ModoRiego, @EstadoRiego)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@HumedadSuelo", humedadSuelo);
                    cmd.Parameters.AddWithValue("@Temperatura", temperatura);
                    cmd.Parameters.AddWithValue("@HumedadAire", humedadAire);
                    cmd.Parameters.AddWithValue("@Luz", luz);
                    cmd.Parameters.AddWithValue("@ModoRiego", modoRiego);
                    cmd.Parameters.AddWithValue("@EstadoRiego", estadoRiego);

                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine("Datos insertados automáticamente en la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar lectura automática: " + ex.Message);
            }
        }

        public DataTable ObtenerTodasLasLecturas()
        {
            try
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                string query = "SELECT HumedadSuelo, Temperatura, HumedadAire, LuzAmbiente, FechaHora FROM LecturasSensores ORDER BY FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener lecturas: " + ex.Message);
                return new DataTable();
            }
        }

        public void InsertarUsuario(string nombre, string correo, string telefono)
        {
            try
            {
                string query = "INSERT INTO clientes (Nombre, Correo, Telefono) VALUES (@Nombre, @Correo, @Telefono)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Usuario insertado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar usuario: " + ex.Message);
            }
        }

        public void EliminarUsuario(int id)
        {
            try
            {
                string query = "DELETE FROM clientes WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Usuario eliminado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message);    
            }
        }

        public void EditarUsuario(int id, string nombre, string correo, string telefono)
        {
            try
            {
                string query = "UPDATE clientes SET Nombre = @Nombre, Correo = @Correo, Telefono = @Telefono WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Telefono", telefono);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Usuario actualizado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar usuario: " + ex.Message);
            }
        }

    }
}
