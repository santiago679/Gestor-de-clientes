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
            DateTime fechaCreacion = DateTime.Now;

            bool vacío = clienteBLL.VerificarVacio(nombre, email, telefono);

            if (vacío)
            {
                MessageBox.Show("Todos los campos son requeridos","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Cliente nuevoCliente = new Cliente()
                {
                    Nombre = nombre,
                    Email = email,
                    Telefono = telefono,
                    FechaRegistro = fechaCreacion
                };

                int filas = clienteBLL.AgregarCliente(nuevoCliente);

                if(filas == 1)
                {
                MessageBox.Show("Cliente agregado con exito","Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Algo salió mal", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }
    }
}