using System;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Tablas
{
    public class ClientesForm : Form
    {
        private readonly ClienteBLL clienteBLL = new ClienteBLL();
        private string usuarioActual = "admin";

        private DataGridView dgvClientes;
        private TextBox txtNombre, txtDocumento, txtDireccion, txtTelefono, txtEmail;
        private Button btnAgregar, btnEditar, btnEliminar;

        public ClientesForm()
        {
            Text = "Gestión de Clientes";
            Width = 700;
            Height = 500;

            dgvClientes = new DataGridView { Dock = DockStyle.Top, Height = 200 };

            txtNombre    = new TextBox { PlaceholderText = "Nombre",    Top = 210, Left = 20, Width = 200 };
            txtDocumento = new TextBox { PlaceholderText = "Documento", Top = 240, Left = 20, Width = 200 };
            txtDireccion = new TextBox { PlaceholderText = "Dirección", Top = 270, Left = 20, Width = 200 };
            txtTelefono  = new TextBox { PlaceholderText = "Teléfono",  Top = 300, Left = 20, Width = 200 };
            txtEmail     = new TextBox { PlaceholderText = "Email",     Top = 330, Left = 20, Width = 200 };

            btnAgregar = new Button { Text = "Agregar", Top = 370, Left = 20 };
            btnEditar  = new Button { Text = "Editar",  Top = 370, Left = 120 };
            btnEliminar= new Button { Text = "Eliminar",Top = 370, Left = 220 };

            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click  += BtnEditar_Click;
            btnEliminar.Click+= BtnEliminar_Click;

            Controls.AddRange(new Control[] { dgvClientes, txtNombre, txtDocumento, txtDireccion, txtTelefono, txtEmail, btnAgregar, btnEditar, btnEliminar });

            Load += (s, e) => CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = clienteBLL.ObtenerClientes();
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            var cli = new Cliente
            {
                StrNombre = txtNombre.Text.Trim(),
                NumDocumento = txtDocumento.Text.Trim(),
                StrDireccion = txtDireccion.Text.Trim(),
                StrTelefono = txtTelefono.Text.Trim(),
                StrEmail = txtEmail.Text.Trim(),
                DtmFechaModifica = DateTime.Now,
                StrUsuarioModifica = usuarioActual
            };

            clienteBLL.AgregarCliente(cli);
            CargarClientes();
            LimpiarCampos();
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) return;
            var cli = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;

            cli.StrNombre = txtNombre.Text.Trim();
            cli.NumDocumento = txtDocumento.Text.Trim();
            cli.StrDireccion = txtDireccion.Text.Trim();
            cli.StrTelefono = txtTelefono.Text.Trim();
            cli.StrEmail = txtEmail.Text.Trim();
            cli.DtmFechaModifica = DateTime.Now;
            cli.StrUsuarioModifica = usuarioActual;

            clienteBLL.EditarCliente(cli);
            CargarClientes();
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0) return;
            var cli = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;

            clienteBLL.EliminarCliente(cli.IdCliente);
            CargarClientes();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDocumento.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
        }
    }
}
