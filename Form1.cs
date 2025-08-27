using System;
using System.Windows.Forms;
using MiProyecto.BLL;
using MiProyecto.ENTITIES; 

namespace MiProyecto.UI
{
    public partial class Form1 : Form
    {
        private ClienteBLL clienteBLL;

        public Form1()
        {
            InitializeComponent();

            /*
               Cambiar ubicación de la cadena de conexión
             */
            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=GestionClientes;Integrated Security=True;Encrypt=False";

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
            Agregar agregar = new Agregar(); 
            agregar.ShowDialog();            
            CargarClientes();                 
        }

    }
}
