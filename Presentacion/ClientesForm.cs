using System;
using System.Drawing;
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
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar;
        private Label lblNombre, lblDocumento, lblDireccion, lblTelefono, lblEmail;
        private Panel panelFormulario;

        public ClientesForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarDataGridView();
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Clientes";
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
                Height = 200,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };
        }

        private void ConfigurarDataGridView()
        {
            dgvClientes = new DataGridView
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
            lblDocumento = new Label { Text = "Documento:", Location = new Point(220, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblDireccion = new Label { Text = "Dirección:", Location = new Point(420, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblTelefono = new Label { Text = "Teléfono:", Location = new Point(620, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblEmail = new Label { Text = "Email:", Location = new Point(820, 20), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            // TextBoxes
            txtNombre = new TextBox { Location = new Point(20, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtDocumento = new TextBox { Location = new Point(220, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtDireccion = new TextBox { Location = new Point(420, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtTelefono = new TextBox { Location = new Point(620, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtEmail = new TextBox { Location = new Point(820, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };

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

            // Agregar controles al panel
            panelFormulario.Controls.AddRange(new Control[] 
            { 
                lblNombre, lblDocumento, lblDireccion, lblTelefono, lblEmail,
                txtNombre, txtDocumento, txtDireccion, txtTelefono, txtEmail,
                btnAgregar, btnEditar, btnEliminar, btnLimpiar
            });

            // Agregar controles principales al formulario
            Controls.Add(dgvClientes);
            Controls.Add(panelFormulario);
        }

        private void ConfigurarEventos()
        {
            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;
            Load += ClientesForm_Load;
        }

        private void ClientesForm_Load(object? sender, EventArgs e)
        {
            CargarClientes();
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

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var cliente = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;
                txtNombre.Text = cliente.StrNombre;
                txtDocumento.Text = cliente.NumDocumento;
                txtDireccion.Text = cliente.StrDireccion;
                txtTelefono.Text = cliente.StrTelefono;
                txtEmail.Text = cliente.StrEmail;
            }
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
