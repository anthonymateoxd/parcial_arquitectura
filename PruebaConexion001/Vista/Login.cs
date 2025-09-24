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
    public partial class Login : Form
    {
        // Credenciales simples predefinidas
        private const string USUARIO_VALIDO = "admin";
        private const string CONTRASENA_VALIDA = "1234";

        public Login()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Puedes agregar validación en tiempo real si lo deseas
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Puedes agregar validación en tiempo real si lo deseas
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ValidarLogin();
            // Crear una nueva instancia del formulario principal (Form1)
        }

        private void ValidarLogin()
        {
            string usuario = textBox1.Text.Trim();
            string contrasena = textBox2.Text;

            // Validar que no estén vacíos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos vacíos",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar credenciales
            if (usuario == USUARIO_VALIDO && contrasena == CONTRASENA_VALIDA)
            {
                // Credenciales correctas, abrir Form1
                this.Hide(); // Ocultar el formulario de login
                DashBorad formPrincipal = new DashBorad();
                formPrincipal.ShowDialog();
                this.Close(); // Cerrar el login cuando se cierre el form principal
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de login",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Limpiar campos para reintentar
                textBox2.Text = "";
                textBox2.Focus();
            }
        }

        // Opcional: Permitir login con Enter
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                ValidarLogin();
                e.Handled = true; // Evitar el sonido del sistema
            }
        }

        // Opcional: Validar también con Enter en el textbox de usuario
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                // Pasar el foco al textbox de contraseña
                textBox2.Focus();
                e.Handled = true;
            }
        }
    }
}
