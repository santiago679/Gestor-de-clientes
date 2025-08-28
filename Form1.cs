using MiProyecto.BLL;
using MiProyecto.ENTITIES; 
using System;
using System.Collections.Generic;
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
            clienteBLL = new ClienteBLL();
            CargarClientes();
        }
        private void CargarClientes()
        {
            List<Cliente> clientes = clienteBLL.ObtenerClientes();
            dataGridView1.DataSource = clientes;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNuevoContacto_Click(object sender, EventArgs e)
        {
            Agregar agregar = new Agregar(clienteBLL);
            agregar.Show();
            this.Hide();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar editar = new Editar(clienteBLL);
            editar.Show();
            this.Hide();
        }
    }
}
