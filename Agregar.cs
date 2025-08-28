using MiProyecto.BLL;
using MiProyecto.ENTITIES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Configuration;

namespace MiProyecto.UI
{
    public partial class Agregar : Form
    {
        private ClienteBLL clienteBLL;
        public Agregar(ClienteBLL clienteBLL)
        {
            InitializeComponent();
            this.clienteBLL = clienteBLL;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string email = txtEmail.Text;
            string telefono = txtTelefono.Text;

            Cliente nuevoCliente = new Cliente
            {
                Nombre = nombre,
                Email = email,
                Telefono = telefono
            };

            int filas = clienteBLL.AgregarCliente(nuevoCliente);

            if (filas == 0)
            {
                MessageBox.Show("Por favor complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (filas == 1)
            {
                MessageBox.Show("Se ha agregado el registro correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ha ocurrido un error inesperado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}