using MiProyecto.BLL;
using MiProyecto.ENTITIES; 
using System;
using System.Configuration;
using System.Windows.Forms;

namespace MiProyecto.UI
{
    public partial class Form1 : Form
    {
        private ClienteBLL clienteBLL;

        public Form1()
        {
            InitializeComponent();

            // Leer la cadena de conexión desde App.config
            string connectionString = ConfigurationManager
                                        .ConnectionStrings["MiConexion"]
                                        .ConnectionString;

            clienteBLL = new ClienteBLL(connectionString);

            CargarClientes();
        }

        private void CargarClientes()
        {
            var clientes = clienteBLL.ObtenerClientes();
            dataGridView1.DataSource = clientes;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNuevoContacto_Click(object sender, EventArgs e)
        {
            Agregar agregar = new Agregar(clienteBLL); 
            agregar.ShowDialog();            
            CargarClientes();                 
        }

    }
}
