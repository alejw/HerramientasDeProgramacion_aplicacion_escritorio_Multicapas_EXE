using System;
using System.Drawing;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Seguridad
{
    public class EmpleadosForm : Form
    {
        private readonly EmpleadoBLL empleadoBLL = new EmpleadoBLL();
        private readonly RolBLL rolBLL = new RolBLL();
        private string usuarioActual = "admin";

        private DataGridView dgvEmpleados;
        private TextBox txtNombre, txtDocumento, txtDireccion, txtTelefono, txtEmail, txtDatosAdicionales;
        private ComboBox cboRol;
        private DateTimePicker dtpIngreso, dtpRetiro;
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar;
        private Label lblNombre, lblDocumento, lblDireccion, lblTelefono, lblEmail, lblRol, lblIngreso, lblRetiro, lblDatos;
        private Panel panelFormulario;

        public EmpleadosForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarDataGridView();
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Empleados";
            Size = new Size(1200, 700);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 600);
            BackColor = Color.FromArgb(240, 240, 240);
        }

        private void ConfigurarFormulario()
        {
            // Panel para el formulario de entrada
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
            dgvEmpleados = new DataGridView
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
            
            lblRol = new Label { Text = "Rol:", Location = new Point(20, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblIngreso = new Label { Text = "F. Ingreso:", Location = new Point(220, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblRetiro = new Label { Text = "F. Retiro:", Location = new Point(420, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblDatos = new Label { Text = "Datos Adic.:", Location = new Point(620, 80), Size = new Size(80, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            // TextBoxes
            txtNombre = new TextBox { Location = new Point(20, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtDocumento = new TextBox { Location = new Point(220, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtDireccion = new TextBox { Location = new Point(420, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtTelefono = new TextBox { Location = new Point(620, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };
            txtEmail = new TextBox { Location = new Point(820, 40), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };

            // ComboBox y DateTimePickers
            cboRol = new ComboBox { Location = new Point(20, 100), Size = new Size(180, 25), Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            dtpIngreso = new DateTimePicker { Location = new Point(220, 100), Size = new Size(180, 25), Font = new Font("Segoe UI", 9), Format = DateTimePickerFormat.Short };
            dtpRetiro = new DateTimePicker { Location = new Point(420, 100), Size = new Size(180, 25), Font = new Font("Segoe UI", 9), Format = DateTimePickerFormat.Short };
            txtDatosAdicionales = new TextBox { Location = new Point(620, 100), Size = new Size(180, 25), Font = new Font("Segoe UI", 9) };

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
                lblNombre, lblDocumento, lblDireccion, lblTelefono, lblEmail, lblRol, lblIngreso, lblRetiro, lblDatos,
                txtNombre, txtDocumento, txtDireccion, txtTelefono, txtEmail, cboRol, dtpIngreso, dtpRetiro, txtDatosAdicionales,
                btnAgregar, btnEditar, btnEliminar, btnLimpiar
            });

            // Agregar controles principales al formulario
            Controls.Add(dgvEmpleados);
            Controls.Add(panelFormulario);
        }

        private void ConfigurarEventos()
        {
            btnAgregar.Click += BtnAgregar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            dgvEmpleados.SelectionChanged += DgvEmpleados_SelectionChanged;
            Load += EmpleadosForm_Load;
        }

        private void EmpleadosForm_Load(object? sender, EventArgs e)
        {
            CargarEmpleados();
            CargarRoles();
        }

        private void CargarEmpleados()
        {
            try
            {
                var empleados = empleadoBLL.ObtenerEmpleados();
                dgvEmpleados.DataSource = null; // Limpiar datos anteriores
                dgvEmpleados.DataSource = empleados;

                // Asegurar que las columnas se muestren correctamente
                if (dgvEmpleados.Columns.Count > 0)
                {
                    dgvEmpleados.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    dgvEmpleados.Refresh();
                }

                // Actualizar el título con el número de empleados
                Text = $"Gestión de Empleados ({(empleados?.Count ?? 0)} empleados)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarRoles()
        {
            try
            {
                cboRol.DataSource = rolBLL.ObtenerRoles();
                cboRol.DisplayMember = "StrDescripcion";
                cboRol.ValueMember = "IdRolEmpleado";
                cboRol.SelectedIndex = -1; // No seleccionar ningún elemento inicialmente
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos()) return;

                var emp = new Empleado
                {
                    StrNombre = txtNombre.Text.Trim(),
                    NumDocumento = txtDocumento.Text.Trim(),
                    StrDireccion = txtDireccion.Text.Trim(),
                    StrTelefono = txtTelefono.Text.Trim(),
                    StrEmail = txtEmail.Text.Trim(),
                    IdRolEmpleado = Convert.ToInt32(cboRol.SelectedValue),
                    DtmIngreso = dtpIngreso.Value,
                    DtmRetiro = dtpRetiro.Value,
                    StrDatosAdicionales = txtDatosAdicionales.Text.Trim(),
                    DtmFechaModifica = DateTime.Now,
                    StrUsuarioModifico = usuarioActual
                };

                empleadoBLL.AgregarEmpleado(emp);
                MessageBox.Show("Empleado agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEmpleados();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar empleado: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvEmpleados.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un empleado para editar.", "Advertencia", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidarCampos()) return;

                var emp = (Empleado)dgvEmpleados.SelectedRows[0].DataBoundItem;

                emp.StrNombre = txtNombre.Text.Trim();
                emp.NumDocumento = txtDocumento.Text.Trim();
                emp.StrDireccion = txtDireccion.Text.Trim();
                emp.StrTelefono = txtTelefono.Text.Trim();
                emp.StrEmail = txtEmail.Text.Trim();
                emp.IdRolEmpleado = Convert.ToInt32(cboRol.SelectedValue);
                emp.DtmIngreso = dtpIngreso.Value;
                emp.DtmRetiro = dtpRetiro.Value;
                emp.StrDatosAdicionales = txtDatosAdicionales.Text.Trim();
                emp.DtmFechaModifica = DateTime.Now;
                emp.StrUsuarioModifico = usuarioActual;

                empleadoBLL.EditarEmpleado(emp);
                MessageBox.Show("Empleado editado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarEmpleados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar empleado: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvEmpleados.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un empleado para eliminar.", "Advertencia", 
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var emp = (Empleado)dgvEmpleados.SelectedRows[0].DataBoundItem;
                
                var resultado = MessageBox.Show($"¿Está seguro de eliminar al empleado {emp.StrNombre}?", 
                                              "Confirmar eliminación", 
                                              MessageBoxButtons.YesNo, 
                                              MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    empleadoBLL.EliminarEmpleado(emp.IdEmpleado);
                    MessageBox.Show("Empleado eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEmpleados();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar empleado: {ex.Message}", 
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("El documento es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDocumento.Focus();
                return false;
            }

            if (cboRol.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un rol.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboRol.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDocumento.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDatosAdicionales.Clear();
            cboRol.SelectedIndex = -1;
            dtpIngreso.Value = DateTime.Now;
            dtpRetiro.Value = DateTime.Now;
            
            // Remover selección del DataGridView
            dgvEmpleados.ClearSelection();
        }

        private void DgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count > 0)
            {
                var empleado = (Empleado)dgvEmpleados.SelectedRows[0].DataBoundItem;

                // Llenar los controles con los datos del empleado seleccionado
                txtNombre.Text = empleado.StrNombre ?? "";
                txtDocumento.Text = empleado.NumDocumento ?? "";
                txtDireccion.Text = empleado.StrDireccion ?? "";
                txtTelefono.Text = empleado.StrTelefono ?? "";
                txtEmail.Text = empleado.StrEmail ?? "";
                cboRol.SelectedValue = empleado.IdRolEmpleado;
                dtpIngreso.Value = empleado.DtmIngreso;
                dtpRetiro.Value = empleado.DtmRetiro;
                txtDatosAdicionales.Text = empleado.StrDatosAdicionales ?? "";
            }
        }
    }
}