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
    public partial class DashBorad: Form
    {
        public DashBorad()
        {
            InitializeComponent();
        }

        private void DashBorad_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Crear una nueva instancia del formulario principal (Form1)
            Form1 form1 = new Form1();

            // Mostrar Form1
            form1.Show();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
