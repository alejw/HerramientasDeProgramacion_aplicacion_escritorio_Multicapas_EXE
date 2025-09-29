using System;
using System.Drawing;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Seguridad
{
    public class RolesForm : Form
    {
        private readonly RolBLL rolBLL = new RolBLL();


        private DataGridView dgvRoles;
        private TextBox txtDescripcion;
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar;
        private Label lblDescripcion;
        private Panel panelFormulario;

        public RolesForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarDataGridView();
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Roles";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(600, 400);
            BackColor = Color.FromArgb(240, 240, 240);
        }

        private void ConfigurarFormulario()
        {
            // Panel para el formulario de entrada
            panelFormulario = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 120,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };
        }

        private void ConfigurarDataGridView()
        {
            dgvRoles = new DataGridView
            {
                Dock = DockStyle.Fill,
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
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    SelectionBackColor = Color.FromArgb(173, 216, 230),
                    SelectionForeColor = Color.Black,
                    Font = new Font("Segoe UI", 10),
                    Padding = new Padding(5)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(245, 245, 245)
                },
                RowHeadersVisible = false,
                AllowUserToResizeRows = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 },
                AutoGenerateColumns = true, // Permitir columnas automáticas inicialmente
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
        }

        private void ConfigurarControles()
        {
            // Label
            lblDescripcion = new Label 
            { 
                Text = "Descripción del Rol:", 
                Location = new Point(20, 15), 
                Size = new Size(150, 20), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            // TextBox
            txtDescripcion = new TextBox 
            { 
                Location = new Point(20, 35), 
                Size = new Size(300, 25), 
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Botones con diseño moderno
            btnAgregar = new Button 
            { 
                Text = "📝 Agregar", 
                Location = new Point(350, 35), 
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAgregar.FlatAppearance.BorderSize = 0;

            btnEditar = new Button 
            { 
                Text = "✏️ Editar", 
                Location = new Point(460, 35), 
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEditar.FlatAppearance.BorderSize = 0;

            btnEliminar = new Button 
            { 
                Text = "🗑️ Eliminar", 
                Location = new Point(570, 35), 
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(220, 20, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEliminar.FlatAppearance.BorderSize = 0;

            btnLimpiar = new Button 
            { 
                Text = "🧹 Limpiar", 
                Location = new Point(680, 35), 
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;

            // Agregar controles al panel
            panelFormulario.Controls.AddRange(new Control[] 
            { 
                lblDescripcion, txtDescripcion, btnAgregar, btnEditar, btnEliminar, btnLimpiar
            });

            // Agregar controles principales al formulario
            Controls.Add(dgvRoles);
            Controls.Add(panelFormulario);
        }

        private void ConfigurarEventos()
        {
            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            dgvRoles.SelectionChanged += DgvRoles_SelectionChanged;
            Load += RolesForm_Load;

            // Eventos de hover para botones
            ConfigurarHoverBotones();
        }

        private void ConfigurarHoverBotones()
        {
            // Efectos hover para mejorar la experiencia de usuario
            btnAgregar.MouseEnter += (s, e) => btnAgregar.BackColor = Color.FromArgb(50, 170, 50);
            btnAgregar.MouseLeave += (s, e) => btnAgregar.BackColor = Color.FromArgb(34, 139, 34);

            btnEditar.MouseEnter += (s, e) => btnEditar.BackColor = Color.FromArgb(255, 185, 30);
            btnEditar.MouseLeave += (s, e) => btnEditar.BackColor = Color.FromArgb(255, 165, 0);

            btnEliminar.MouseEnter += (s, e) => btnEliminar.BackColor = Color.FromArgb(240, 40, 80);
            btnEliminar.MouseLeave += (s, e) => btnEliminar.BackColor = Color.FromArgb(220, 20, 60);

            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(125, 125, 125);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(105, 105, 105);
        }

        private void RolesForm_Load(object sender, EventArgs e)
        {
            CargarRoles();
        }

        private void CargarRoles()
        {
            try
            {
                var roles = rolBLL.ObtenerRoles();
                
                // Establecer la fuente de datos
                dgvRoles.DataSource = roles;
                
                // Configurar columnas después de establecer el DataSource
                ConfigurarColumnasDataGrid();
                
                // Actualizar el título con el número de roles
                Text = $"Gestión de Roles ({(roles?.Count ?? 0)} roles)";
                
                // Forzar actualización visual
                dgvRoles.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasDataGrid()
        {
            if (dgvRoles.Columns.Count == 0) return;

            // Primero ocultar todas las columnas innecesarias
            foreach (DataGridViewColumn column in dgvRoles.Columns)
            {
                // Ocultar campos que no queremos mostrar
                if (column.Name.ToLower().Contains("fecha") || 
                    column.Name.ToLower().Contains("usuario") ||
                    column.Name.ToLower().Contains("modifica"))
                {
                    column.Visible = false;
                }
            }

            // Configurar las columnas que sí queremos mostrar
            if (dgvRoles.Columns.Contains("IdRolEmpleado"))
            {
                var colId = dgvRoles.Columns["IdRolEmpleado"];
                colId.HeaderText = "ID";
                colId.Width = 80;
                colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }

            if (dgvRoles.Columns.Contains("StrDescripcion"))
            {
                var colDesc = dgvRoles.Columns["StrDescripcion"];
                colDesc.HeaderText = "Descripción del Rol";
                colDesc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                colDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            // Si no encuentra las columnas por nombre exacto, intentar con variaciones
            foreach (DataGridViewColumn column in dgvRoles.Columns)
            {
                if (column.Name.ToLower().Contains("id") && column.Name.ToLower().Contains("rol"))
                {
                    column.HeaderText = "ID";
                    column.Width = 80;
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (column.Name.ToLower().Contains("descripcion") || column.Name.ToLower().Contains("desc"))
                {
                    column.HeaderText = "Descripción del Rol";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos()) return;

                var rol = new Rol 
                { 
                    StrDescripcion = txtDescripcion.Text.Trim()
                };

                rolBLL.AgregarRol(rol);
                MessageBox.Show("Rol agregado correctamente.", "Éxito", 
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarRoles();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar rol: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvRoles.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un rol para editar.", "Advertencia", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidarCampos()) return;

                var rol = (Rol)dgvRoles.SelectedRows[0].DataBoundItem;
                rol.StrDescripcion = txtDescripcion.Text.Trim();

                rolBLL.EditarRol(rol);
                MessageBox.Show("Rol editado correctamente.", "Éxito", 
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar rol: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvRoles.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un rol para eliminar.", "Advertencia", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var rol = (Rol)dgvRoles.SelectedRows[0].DataBoundItem;
                
                var resultado = MessageBox.Show($"¿Está seguro de eliminar el rol '{rol.StrDescripcion}'?\n\nEsta acción no se puede deshacer.", 
                                              "Confirmar eliminación", 
                                              MessageBoxButtons.YesNo, 
                                              MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    rolBLL.EliminarRol(rol.IdRolEmpleado);
                    MessageBox.Show("Rol eliminado correctamente.", "Éxito", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarRoles();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar rol: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("La descripción del rol es obligatoria.", "Validación", 
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return false;
            }

            if (txtDescripcion.Text.Trim().Length < 3)
            {
                MessageBox.Show("La descripción debe tener al menos 3 caracteres.", "Validación", 
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtDescripcion.Clear();
            
            // Remover selección del DataGridView
            dgvRoles.ClearSelection();
            
            // Enfocar el campo de descripción
            txtDescripcion.Focus();
        }

        private void DgvRoles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count > 0)
            {
                var rol = (Rol)dgvRoles.SelectedRows[0].DataBoundItem;
                txtDescripcion.Text = rol.StrDescripcion ?? "";
            }
        }
    }
}