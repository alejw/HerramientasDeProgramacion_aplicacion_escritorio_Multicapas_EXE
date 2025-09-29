using System;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Tablas
{
    public class ProductosForm : Form
    {
        private readonly ProductoBLL productoBLL = new ProductoBLL();
        private DataGridView dgvProductos;
        private TextBox txtNombre, txtCodigo, txtPrecio;
        private Button btnAgregar, btnEditar, btnEliminar;

        public ProductosForm()
        {
            Text = "Gestión de Productos";
            Width = 600;
            Height = 400;

            // ====== Controles ======
            dgvProductos = new DataGridView { Dock = DockStyle.Top, Height = 200 };
            txtNombre = new TextBox { PlaceholderText = "Nombre", Top = 210, Left = 20, Width = 200 };
            txtCodigo = new TextBox { PlaceholderText = "Código", Top = 240, Left = 20, Width = 200 };
            txtPrecio = new TextBox { PlaceholderText = "Precio", Top = 270, Left = 20, Width = 200 };

            btnAgregar = new Button { Text = "Agregar", Top = 310, Left = 20 };
            btnEditar  = new Button { Text = "Editar",  Top = 310, Left = 120 };
            btnEliminar= new Button { Text = "Eliminar",Top = 310, Left = 220 };

            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click  += BtnEditar_Click;
            btnEliminar.Click+= BtnEliminar_Click;

            Controls.AddRange(new Control[] { dgvProductos, txtNombre, txtCodigo, txtPrecio, btnAgregar, btnEditar, btnEliminar });

            Load += (s, e) => CargarProductos();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = productoBLL.ObtenerProductos();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var prod = new Producto
            {
                Nombre = txtNombre.Text.Trim(),
                Codigo = txtCodigo.Text.Trim(),
                Precio = decimal.Parse(txtPrecio.Text.Trim())
            };

            productoBLL.AgregarProducto(prod);
            CargarProductos();
            LimpiarCampos();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0) return;
            var prod = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;

            prod.Nombre = txtNombre.Text.Trim();
            prod.Codigo = txtCodigo.Text.Trim();
            prod.Precio = decimal.Parse(txtPrecio.Text.Trim());

            productoBLL.EditarProducto(prod);
            CargarProductos();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0) return;
            var prod = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;

            productoBLL.EliminarProducto(prod.IdProducto);
            CargarProductos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCodigo.Clear();
            txtPrecio.Clear();
        }
    }
}
