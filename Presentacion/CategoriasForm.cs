using System;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Tablas
{
    public partial class CategoriasForm : Form
    {
        private readonly CategoriaBLL categoriaBLL = new CategoriaBLL();

        public CategoriasForm()
        {
            InitializeComponent();
            Load += (s, e) => CargarCategorias();
        }

        private void CargarCategorias()
        {
            dgvCategorias.DataSource = categoriaBLL.ObtenerCategorias();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var cat = new Categoria
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            categoriaBLL.AgregarCategoria(cat);
            CargarCategorias();
            LimpiarCampos();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.SelectedRows.Count == 0) return;
            var cat = (Categoria)dgvCategorias.SelectedRows[0].DataBoundItem;

            cat.Nombre = txtNombre.Text.Trim();
            cat.Descripcion = txtDescripcion.Text.Trim();

            categoriaBLL.EditarCategoria(cat);
            CargarCategorias();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.SelectedRows.Count == 0) return;
            var cat = (Categoria)dgvCategorias.SelectedRows[0].DataBoundItem;

            categoriaBLL.EliminarCategoria(cat.IdCategoria);
            CargarCategorias();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
        }
    }
}
