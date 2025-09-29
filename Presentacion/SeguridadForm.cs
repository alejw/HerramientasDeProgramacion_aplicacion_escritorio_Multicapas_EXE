using System;
using System.Drawing;
using System.Windows.Forms;
using Negocio;
using Entidades;
using System.Collections.Generic;

namespace Presentacion.Seguridad
{
    public partial class SeguridadForm : Form
    {
        private readonly SeguridadBLL seguridadBLL = new SeguridadBLL();
        private readonly EmpleadoBLL empleadoBLL = new EmpleadoBLL();
        private string usuarioActual = "admin";

        public SeguridadForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarDataGridView();
            ConfigurarControles();
            ConfigurarEventos();
        }

        private void ConfigurarFormulario()
        {
            // Configuración del formulario principal
            this.Text = "Gestión de Seguridad - Asignación de Usuarios";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 600);
            this.MinimumSize = new Size(800, 500);
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Crear panel de título
            panelTitulo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(70, 130, 180),
                Padding = new Padding(20, 10, 20, 10)
            };

            lblTitulo = new Label
            {
                Text = "🔐 Gestión de Seguridad y Usuarios del Sistema",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelTitulo.Controls.Add(lblTitulo);

            // Crear panel para controles del formulario
            panelFormulario = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 160,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(15)
            };

            // Agregar paneles al formulario
            this.Controls.Add(panelTitulo);
            this.Controls.Add(panelFormulario);
        }

        private void ConfigurarDataGridView()
        {
            // Mejorar configuración del DataGridView existente
            dgvAsignaciones.Dock = DockStyle.Fill;
            dgvAsignaciones.AutoGenerateColumns = false;
            dgvAsignaciones.AllowUserToAddRows = false;
            dgvAsignaciones.AllowUserToDeleteRows = false;
            dgvAsignaciones.ReadOnly = true;
            dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignaciones.MultiSelect = false;
            dgvAsignaciones.BackgroundColor = Color.White;
            dgvAsignaciones.BorderStyle = BorderStyle.Fixed3D;
            dgvAsignaciones.RowHeadersVisible = false;
            dgvAsignaciones.AllowUserToResizeRows = false;
            dgvAsignaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAsignaciones.ColumnHeadersHeight = 40;
            dgvAsignaciones.RowTemplate.Height = 35;

            // Estilos del DataGridView
            dgvAsignaciones.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            dgvAsignaciones.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.Black,
                SelectionBackColor = Color.FromArgb(173, 216, 230),
                SelectionForeColor = Color.Black,
                Font = new Font("Segoe UI", 9),
                Padding = new Padding(5)
            };

            dgvAsignaciones.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(245, 245, 245)
            };

            // Configurar columnas específicas
            dgvAsignaciones.ColumnCount = 4;

            // Columna ID (oculta)
            dgvAsignaciones.Columns[0].Name = "IdSeguridad";
            dgvAsignaciones.Columns[0].HeaderText = "ID";
            dgvAsignaciones.Columns[0].DataPropertyName = "IdSeguridad";
            dgvAsignaciones.Columns[0].Visible = false;

            // Columna Usuario
            dgvAsignaciones.Columns[1].Name = "StrUsuario";
            dgvAsignaciones.Columns[1].HeaderText = "Usuario";
            dgvAsignaciones.Columns[1].DataPropertyName = "StrUsuario";
            dgvAsignaciones.Columns[1].Width = 150;
            dgvAsignaciones.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Columna Empleado

            dgvAsignaciones.Columns[2].DataPropertyName = "StrNombre";
            dgvAsignaciones.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvAsignaciones.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // Columna Estado (nueva)
            dgvAsignaciones.Columns[3].Name = "Estado";
            dgvAsignaciones.Columns[3].HeaderText = "Estado";
            dgvAsignaciones.Columns[3].Width = 100;
            dgvAsignaciones.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAsignaciones.Columns[3].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);

            // NO mostrar la columna de clave por seguridad
        }

        private void ConfigurarControles()
        {
            // Configurar controles existentes
            txtUsuario.MaxLength = 20;
            txtClave.MaxLength = 50;
            txtClave.UseSystemPasswordChar = true;

            // Crear y configurar controles adicionales
            CrearControlesAdicionales();
            RepositionarControlesExistentes();
            ConfigurarEstilosControles();
        }

        private void CrearControlesAdicionales()
        {
            // Campo de confirmación de contraseña
            lblConfirmarClave = new Label
            {
                Text = "Confirmar Contraseña:",
                Location = new Point(610, 15),
                Size = new Size(130, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            txtConfirmarClave = new TextBox
            {
                Location = new Point(610, 35),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true,
                MaxLength = 50
            };

            panelFormulario.Controls.Add(lblConfirmarClave);
            panelFormulario.Controls.Add(txtConfirmarClave);
        }

        private void RepositionarControlesExistentes()
        {
            // Crear y posicionar labels para controles existentes
            var lblEmpleado = new Label
            {
                Text = "Empleado:",
                Location = new Point(20, 15),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            var lblUsuario = new Label
            {
                Text = "Nombre de Usuario:",
                Location = new Point(250, 15),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            var lblClave = new Label
            {
                Text = "Contraseña:",
                Location = new Point(430, 15),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            // Reposicionar controles existentes
            cboEmpleado.Location = new Point(20, 35);
            cboEmpleado.Size = new Size(200, 25);
            cboEmpleado.Font = new Font("Segoe UI", 9);

            txtUsuario.Location = new Point(250, 35);
            txtUsuario.Size = new Size(150, 25);
            txtUsuario.Font = new Font("Segoe UI", 9);
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;

            txtClave.Location = new Point(430, 35);
            txtClave.Size = new Size(150, 25);
            txtClave.Font = new Font("Segoe UI", 9);
            txtClave.BorderStyle = BorderStyle.FixedSingle;

            // Checkbox para mostrar contraseñas
            chkMostrarClave.Location = new Point(430, 65);
            chkMostrarClave.Size = new Size(150, 20);
            chkMostrarClave.Font = new Font("Segoe UI", 8);
            chkMostrarClave.Text = "Mostrar contraseñas";

            // Agregar labels al panel
            panelFormulario.Controls.Add(lblEmpleado);
            panelFormulario.Controls.Add(lblUsuario);
            panelFormulario.Controls.Add(lblClave);

            // Mover controles existentes al panel
            this.Controls.Remove(cboEmpleado);
            this.Controls.Remove(txtUsuario);
            this.Controls.Remove(txtClave);
            this.Controls.Remove(chkMostrarClave);

            panelFormulario.Controls.Add(cboEmpleado);
            panelFormulario.Controls.Add(txtUsuario);
            panelFormulario.Controls.Add(txtClave);
            panelFormulario.Controls.Add(chkMostrarClave);
        }

        private void ConfigurarEstilosControles()
        {
            // Reposicionar y estilizar botones
            btnAsignar.Location = new Point(20, 100);
            btnAsignar.Size = new Size(130, 40);
            btnAsignar.BackColor = Color.FromArgb(34, 139, 34);
            btnAsignar.ForeColor = Color.White;
            btnAsignar.FlatStyle = FlatStyle.Flat;
            btnAsignar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAsignar.Text = "👤 Asignar Usuario";
            btnAsignar.Cursor = Cursors.Hand;
            btnAsignar.FlatAppearance.BorderSize = 0;

            btnCambiarClave.Location = new Point(160, 100);
            btnCambiarClave.Size = new Size(130, 40);
            btnCambiarClave.BackColor = Color.FromArgb(255, 165, 0);
            btnCambiarClave.ForeColor = Color.White;
            btnCambiarClave.FlatStyle = FlatStyle.Flat;
            btnCambiarClave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCambiarClave.Text = "🔑 Cambiar Clave";
            btnCambiarClave.Cursor = Cursors.Hand;
            btnCambiarClave.FlatAppearance.BorderSize = 0;

            btnQuitar.Location = new Point(300, 100);
            btnQuitar.Size = new Size(130, 40);
            btnQuitar.BackColor = Color.FromArgb(220, 20, 60);
            btnQuitar.ForeColor = Color.White;
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnQuitar.Text = "🚫 Quitar Acceso";
            btnQuitar.Cursor = Cursors.Hand;
            btnQuitar.FlatAppearance.BorderSize = 0;

            btnLimpiar.Location = new Point(440, 100);
            btnLimpiar.Size = new Size(100, 40);
            btnLimpiar.BackColor = Color.FromArgb(105, 105, 105);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnLimpiar.Text = "🧹 Limpiar";
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;

            // Mover botones al panel
            this.Controls.Remove(btnAsignar);
            this.Controls.Remove(btnCambiarClave);
            this.Controls.Remove(btnQuitar);
            this.Controls.Remove(btnLimpiar);

            panelFormulario.Controls.Add(btnAsignar);
            panelFormulario.Controls.Add(btnCambiarClave);
            panelFormulario.Controls.Add(btnQuitar);
            panelFormulario.Controls.Add(btnLimpiar);
        }

        private void ConfigurarEventos()
        {
            // Eventos principales
            Load += (s, e) => { CargarEmpleados(); CargarAsignaciones(); };
            
            // Eventos de validación
            txtClave.TextChanged += ValidarFormulario;
            txtConfirmarClave.TextChanged += ValidarFormulario;
            txtUsuario.TextChanged += ValidarFormulario;
            cboEmpleado.SelectedIndexChanged += CboEmpleado_SelectedIndexChanged;
            
            // Eventos de selección
            dgvAsignaciones.SelectionChanged += DgvAsignaciones_SelectionChanged;

            // Efectos hover para botones
            ConfigurarHoverBotones();

            // Validar formulario inicialmente
            ValidarFormulario(null, null);
        }

        private void ConfigurarHoverBotones()
        {
            btnAsignar.MouseEnter += (s, e) => btnAsignar.BackColor = Color.FromArgb(50, 170, 50);
            btnAsignar.MouseLeave += (s, e) => btnAsignar.BackColor = Color.FromArgb(34, 139, 34);

            btnCambiarClave.MouseEnter += (s, e) => btnCambiarClave.BackColor = Color.FromArgb(255, 185, 30);
            btnCambiarClave.MouseLeave += (s, e) => btnCambiarClave.BackColor = Color.FromArgb(255, 165, 0);

            btnQuitar.MouseEnter += (s, e) => btnQuitar.BackColor = Color.FromArgb(240, 40, 80);
            btnQuitar.MouseLeave += (s, e) => btnQuitar.BackColor = Color.FromArgb(220, 20, 60);

            btnLimpiar.MouseEnter += (s, e) => btnLimpiar.BackColor = Color.FromArgb(125, 125, 125);
            btnLimpiar.MouseLeave += (s, e) => btnLimpiar.BackColor = Color.FromArgb(105, 105, 105);
        }

        private void CargarEmpleados()
        {
            try
            {
                var empleados = empleadoBLL.ObtenerEmpleados();
                cboEmpleado.DataSource = empleados;
                cboEmpleado.DisplayMember = "StrNombre";
                cboEmpleado.ValueMember = "IdEmpleado";
                cboEmpleado.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAsignaciones()
        {
            try
            {
                var asignaciones = seguridadBLL.ObtenerAsignaciones();
                dgvAsignaciones.DataSource = asignaciones;

                // Agregar estado a cada fila
                foreach (DataGridViewRow row in dgvAsignaciones.Rows)
                {
                    if (row.Cells["Estado"] != null)
                        row.Cells["Estado"].Value = "Activo";
                }

                // Actualizar título con contador
                this.Text = $"Gestión de Seguridad - Usuarios Activos: {asignaciones?.Count ?? 0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar asignaciones: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAsignar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidarDatos()) return;

                var seg = new Entidades.Seguridad
                {
                    IdEmpleado = (int)cboEmpleado.SelectedValue,
                    StrUsuario = txtUsuario.Text.Trim(),
                    StrClave = txtClave.Text.Trim(),
                    DtmFechaModifica = DateTime.Now,
                    StrUsuarioModifico = usuarioActual
                };

                seguridadBLL.AsignarUsuario(seg);
                MessageBox.Show("Usuario asignado correctamente.", "Éxito",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarAsignaciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al asignar usuario: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnQuitar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvAsignaciones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un usuario para quitar el acceso.", "Advertencia",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var seg = (Entidades.Seguridad)dgvAsignaciones.SelectedRows[0].DataBoundItem;

                var resultado = MessageBox.Show($"¿Está seguro de quitar el acceso al usuario '{seg.StrUsuario}'?\n\nEsta acción eliminará permanentemente el usuario del sistema.",
                                              "Confirmar eliminación",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    seguridadBLL.EliminarAsignacion(seg.IdSeguridad);
                    MessageBox.Show("Acceso eliminado correctamente.", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarAsignaciones();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar acceso: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnCambiarClave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvAsignaciones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario para cambiar la clave.",
                                  "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidarClaves()) return;

                var seg = (Entidades.Seguridad)dgvAsignaciones.SelectedRows[0].DataBoundItem;
                seg.StrClave = txtClave.Text.Trim();
                seg.DtmFechaModifica = DateTime.Now;
                seg.StrUsuarioModifico = usuarioActual;

                seguridadBLL.ActualizarClave(seg);
                MessageBox.Show("Contraseña cambiada correctamente.", "Éxito",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarAsignaciones();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar contraseña: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChkMostrarClave_CheckedChanged(object? sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
            if (txtConfirmarClave != null)
                txtConfirmarClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        private void CboEmpleado_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboEmpleado.SelectedValue != null && cboEmpleado.SelectedItem is Empleado empleado)
            {
                // Sugerir nombre de usuario basado en el empleado seleccionado
                if (!string.IsNullOrEmpty(empleado.StrNombre))
                {
                    var nombres = empleado.StrNombre.Split(' ');
                    var sugerencia = nombres[0].ToLower();
                    if (nombres.Length > 1)
                        sugerencia += nombres[nombres.Length - 1].Substring(0, 1).ToLower();

                    txtUsuario.Text = sugerencia;
                }
            }
            ValidarFormulario(null, null);
        }

        private void ValidarFormulario(object? sender, EventArgs e)
        {
            bool formularioValido = cboEmpleado.SelectedValue != null &&
                                   !string.IsNullOrWhiteSpace(txtUsuario.Text) &&
                                   !string.IsNullOrWhiteSpace(txtClave.Text);

            bool clavesCoinciden = txtClave.Text == txtConfirmarClave.Text;

            btnAsignar.Enabled = formularioValido && clavesCoinciden;
            btnCambiarClave.Enabled = !string.IsNullOrWhiteSpace(txtClave.Text) && clavesCoinciden;

            // Cambiar color del campo si las contraseñas no coinciden
            if (!string.IsNullOrEmpty(txtConfirmarClave.Text))
            {
                txtConfirmarClave.BackColor = clavesCoinciden ? Color.White : Color.LightPink;
            }
            else
            {
                txtConfirmarClave.BackColor = Color.White;
            }
        }

        private bool ValidarDatos()
        {
            if (cboEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un empleado.", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboEmpleado.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Debe ingresar un nombre de usuario.", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }

            if (txtUsuario.Text.Length < 3)
            {
                MessageBox.Show("El nombre de usuario debe tener al menos 3 caracteres.", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }

            return ValidarClaves();
        }

        private bool ValidarClaves()
        {
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Debe ingresar una contraseña.", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return false;
            }

            if (txtClave.Text.Length < 4)
            {
                MessageBox.Show("La contraseña debe tener al menos 4 caracteres.", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return false;
            }

            if (txtClave.Text != txtConfirmarClave.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Validación",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmarClave.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            cboEmpleado.SelectedIndex = -1;
            txtUsuario.Clear();
            txtClave.Clear();
            if (txtConfirmarClave != null)
                txtConfirmarClave.Clear();
            chkMostrarClave.Checked = false;
            dgvAsignaciones.ClearSelection();
            txtConfirmarClave.BackColor = Color.White;
        }

        private void DgvAsignaciones_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAsignaciones.SelectedRows.Count > 0)
            {
                var seg = (Entidades.Seguridad)dgvAsignaciones.SelectedRows[0].DataBoundItem;
                cboEmpleado.SelectedValue = seg.IdEmpleado;
                txtUsuario.Text = seg.StrUsuario ?? "";
                // No cargar la contraseña por seguridad
                txtClave.Clear();
                txtConfirmarClave.Clear();
            }
        }
    }
}