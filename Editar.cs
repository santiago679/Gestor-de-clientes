using MiProyecto.BLL;
using MiProyecto.ENTITIES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiProyecto.UI
{
    public partial class Editar : Form
    {
        ClienteBLL clienteBLL;
        public Editar(ClienteBLL clienteBLL)
        {
            InitializeComponent();
            this.clienteBLL = clienteBLL;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string email = txtEmail.Text;
            string telefono = txtTelefono.Text;
            string idTexto = txtID.Text;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Por favor complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(idTexto, out int id))
            {
                MessageBox.Show("ID inválido. Debe ser un número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cliente cliente = new Cliente
            {
                Email = email,
                Telefono = telefono,
                Nombre = nombre,
                Id = id
            };

            int filas = clienteBLL.ActualizarCliente(cliente);

            if (filas == 1)
            {
                MessageBox.Show("El registro se ha actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (filas == 0)
            {
                MessageBox.Show("No se encontró el cliente con ese ID.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Ha ocurrido un error inesperado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
