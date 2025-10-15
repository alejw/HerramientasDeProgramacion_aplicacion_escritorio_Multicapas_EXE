using System;
using System.Drawing;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Tablas
{
    public class ProductosForm : Form
    {
        private readonly ProductoBLL productoBLL = new ProductoBLL();
        private DataGridView dgvProductos;
        private TextBox txtNombre, txtCodigo, txtPrecioVenta, txtPrecioCompra, txtStock, 
                        txtCategoria, txtDetalle, txtFoto;
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar;
        private Label lblNombre, lblCodigo, lblPrecioVenta, lblPrecioCompra, lblStock,
                      lblCategoria, lblDetalle, lblFoto;
        private Panel panelFormulario;

        public ProductosForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarDataGridView();
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Productos";
            Size = new Size(1200, 700);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 600);
            BackColor = Color.FromArgb(240, 240, 240);
        }

        private void ConfigurarFormulario()
        {
            panelFormulario = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 250, // Aumentamos la altura para los nuevos campos
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };
        }

        private void ConfigurarDataGridView()
        {
            dgvProductos = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(70, 130, 180),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    SelectionBackColor = Color.FromArgb(173, 216, 230),
                    SelectionForeColor = Color.Black,
                    Font = new Font("Segoe UI", 9)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(245, 245, 245)
                },
                RowHeadersVisible = false,
                AllowUserToResizeRows = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 35,
                RowTemplate = { Height = 30 }
            };
        }

        private void ConfigurarControles()
        {
            // Labels
            lblNombre = new Label { Text = "Nombre:", Location = new Point(20, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblCodigo = new Label { Text = "Código:", Location = new Point(220, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblPrecioVenta = new Label { Text = "Precio Venta:", Location = new Point(420, 20), Size = new Size(100, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblPrecioCompra = new Label { Text = "Precio Compra:", Location = new Point(620, 20), Size = new Size(100, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblStock = new Label { Text = "Stock:", Location = new Point(820, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblCategoria = new Label { Text = "Categoría:", Location = new Point(20, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblDetalle = new Label { Text = "Detalle:", Location = new Point(220, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblFoto = new Label { Text = "Foto:", Location = new Point(620, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            // TextBoxes primera fila
            txtNombre = new TextBox { Location = new Point(20, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtCodigo = new TextBox { Location = new Point(220, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtPrecioVenta = new TextBox { Location = new Point(420, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtPrecioCompra = new TextBox { Location = new Point(620, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtStock = new TextBox { Location = new Point(820, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };

            // TextBoxes segunda fila
            txtCategoria = new TextBox { Location = new Point(20, 100), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtDetalle = new TextBox { Location = new Point(220, 100), Size = new Size(380, 25), Font = new Font("Segoe UI", 9) };
            txtFoto = new TextBox { Location = new Point(620, 100), Size = new Size(380, 25), Font = new Font("Segoe UI", 9) };

            // Botones
            btnAgregar = new Button
            {
                Text = "Agregar",
                Location = new Point(20, 140),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAgregar.FlatAppearance.BorderSize = 0;

            btnEditar = new Button
            {
                Text = "Editar",
                Location = new Point(130, 140),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnEditar.FlatAppearance.BorderSize = 0;

            btnEliminar = new Button
            {
                Text = "Eliminar",
                Location = new Point(240, 140),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(220, 20, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnEliminar.FlatAppearance.BorderSize = 0;

            btnLimpiar = new Button
            {
                Text = "Limpiar",
                Location = new Point(350, 140),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;

            // Agregar todos los controles al panel
            panelFormulario.Controls.AddRange(new Control[]
            {
                lblNombre, lblCodigo, lblPrecioVenta, lblPrecioCompra, lblStock,
                lblCategoria, lblDetalle, lblFoto,
                txtNombre, txtCodigo, txtPrecioVenta, txtPrecioCompra, txtStock,
                txtCategoria, txtDetalle, txtFoto,
                btnAgregar, btnEditar, btnEliminar, btnLimpiar
            });

            // Agregar controles principales al formulario
            Controls.Add(dgvProductos);
            Controls.Add(panelFormulario);
        }

        private void ConfigurarEventos()
        {
            Load += ProductosForm_Load;
            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;
        }

        private void ProductosForm_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void DgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                var producto = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;
                txtNombre.Text = producto.Nombre;
                txtCodigo.Text = producto.Codigo;
                txtPrecioVenta.Text = producto.PrecioVenta.ToString();
                txtPrecioCompra.Text = producto.PrecioCompra.ToString();
                txtStock.Text = producto.Stock.ToString();
                txtCategoria.Text = producto.IdCategoria.ToString();
                txtDetalle.Text = producto.Detalle;
                txtFoto.Text = producto.Foto;
            }
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = productoBLL.ObtenerProductos();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                var producto = new Producto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Codigo = txtCodigo.Text.Trim(),
                    PrecioVenta = decimal.Parse(txtPrecioVenta.Text.Trim()),
                    PrecioCompra = decimal.Parse(txtPrecioCompra.Text.Trim()),
                    Stock = int.Parse(txtStock.Text.Trim()),
                    IdCategoria = int.Parse(txtCategoria.Text.Trim()),
                    Detalle = txtDetalle.Text.Trim(),
                    Foto = txtFoto.Text.Trim(),
                    FechaModifica = DateTime.Now,
                    UsuarioModifica = "admin"
                };

                productoBLL.AgregarProducto(producto);
                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0) return;

            try
            {
                var producto = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;
                producto.Nombre = txtNombre.Text.Trim();
                producto.Codigo = txtCodigo.Text.Trim();
                producto.PrecioVenta = decimal.Parse(txtPrecioVenta.Text.Trim());
                producto.PrecioCompra = decimal.Parse(txtPrecioCompra.Text.Trim());
                producto.Stock = int.Parse(txtStock.Text.Trim());
                producto.IdCategoria = int.Parse(txtCategoria.Text.Trim());
                producto.Detalle = txtDetalle.Text.Trim();
                producto.Foto = txtFoto.Text.Trim();
                producto.FechaModifica = DateTime.Now;
                producto.UsuarioModifica = "admin"; // o el usuario actual

                productoBLL.EditarProducto(producto);
                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            txtPrecioVenta.Clear();
            txtPrecioCompra.Clear();
            txtStock.Clear();
            txtCategoria.Clear();
            txtDetalle.Clear();
            txtFoto.Clear();
            txtNombre.Focus();
        }
    }
}
