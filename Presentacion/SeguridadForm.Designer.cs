namespace Presentacion.Seguridad
{
    partial class SeguridadForm
    {
        private System.ComponentModel.IContainer components = null;

        // Declaración de todos los controles
        private System.Windows.Forms.TextBox txtConfirmarClave;
        private System.Windows.Forms.Label lblConfirmarClave;
        private System.Windows.Forms.Panel panelTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelFormulario;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
        private System.Windows.Forms.ComboBox cboEmpleado;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Button btnAsignar;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnCambiarClave;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.CheckBox chkMostrarClave;
        // Agregamos las declaraciones faltantes
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblClave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboEmpleado = new System.Windows.Forms.ComboBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.dgvAsignaciones = new System.Windows.Forms.DataGridView();
            this.btnAsignar = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.txtConfirmarClave = new System.Windows.Forms.TextBox();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblClave = new System.Windows.Forms.Label();
            this.lblConfirmarClave = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelFormulario = new System.Windows.Forms.Panel();
            this.panelTitulo = new System.Windows.Forms.Panel();
            this.chkMostrarClave = new System.Windows.Forms.CheckBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCambiarClave = new System.Windows.Forms.Button();

            // Configurar controles
            this.cboEmpleado.Location = new System.Drawing.Point(12, 12);
            this.cboEmpleado.Size = new System.Drawing.Size(200, 23);

            this.txtUsuario.Location = new System.Drawing.Point(12, 41);
            this.txtUsuario.Size = new System.Drawing.Size(200, 23);

            this.txtClave.Location = new System.Drawing.Point(12, 70); 
            this.txtClave.Size = new System.Drawing.Size(200, 23);
            this.txtClave.UseSystemPasswordChar = true;

            this.txtConfirmarClave.Location = new System.Drawing.Point(12, 99);
            this.txtConfirmarClave.Size = new System.Drawing.Size(200, 23);
            this.txtConfirmarClave.UseSystemPasswordChar = true;

            this.dgvAsignaciones.Location = new System.Drawing.Point(12, 128);
            this.dgvAsignaciones.Size = new System.Drawing.Size(560, 200);
            this.dgvAsignaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAsignaciones.ReadOnly = true;
            this.dgvAsignaciones.AllowUserToAddRows = false;
            this.dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAsignaciones.MultiSelect = false;

            this.btnAsignar.Location = new System.Drawing.Point(218, 41);
            this.btnAsignar.Size = new System.Drawing.Size(75, 23);
            this.btnAsignar.Text = "Asignar";
            this.btnAsignar.Click += new System.EventHandler(this.BtnAsignar_Click);

            this.btnQuitar.Location = new System.Drawing.Point(218, 70);
            this.btnQuitar.Size = new System.Drawing.Size(75, 23);
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.Click += new System.EventHandler(this.BtnQuitar_Click);

            this.btnLimpiar.Location = new System.Drawing.Point(218, 99);
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);

            this.btnCambiarClave.Location = new System.Drawing.Point(299, 99);
            this.btnCambiarClave.Size = new System.Drawing.Size(75, 23);
            this.btnCambiarClave.Text = "Cambiar Clave";
            this.btnCambiarClave.Click += new System.EventHandler(this.BtnCambiarClave_Click);

            this.lblEmpleado.Location = new System.Drawing.Point(12, 12);
            this.lblEmpleado.Size = new System.Drawing.Size(100, 23);
            this.lblEmpleado.Text = "Empleado:";

            this.lblUsuario.Location = new System.Drawing.Point(12, 41);
            this.lblUsuario.Size = new System.Drawing.Size(100, 23);
            this.lblUsuario.Text = "Usuario:";

            this.lblClave.Location = new System.Drawing.Point(12, 70);
            this.lblClave.Size = new System.Drawing.Size(100, 23);
            this.lblClave.Text = "Clave:";

            this.lblConfirmarClave.Location = new System.Drawing.Point(12, 99);
            this.lblConfirmarClave.Size = new System.Drawing.Size(120, 23);
            this.lblConfirmarClave.Text = "Confirmar Clave:";

            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Size = new System.Drawing.Size(200, 23);
            this.lblTitulo.Text = "Gestión de Seguridad - Asignación de Usuarios";
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);

            this.panelFormulario.Location = new System.Drawing.Point(12, 35);
            this.panelFormulario.Size = new System.Drawing.Size(776, 513);
            this.panelFormulario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.panelTitulo.Location = new System.Drawing.Point(12, 12);
            this.panelTitulo.Size = new System.Drawing.Size(776, 50);
            this.panelTitulo.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.panelTitulo.Controls.Add(this.lblTitulo);

            this.chkMostrarClave.Location = new System.Drawing.Point(218, 70);
            this.chkMostrarClave.Size = new System.Drawing.Size(120, 23);
            this.chkMostrarClave.Text = "Mostrar Clave";
            this.chkMostrarClave.CheckedChanged += new System.EventHandler(this.ChkMostrarClave_CheckedChanged);

            // Configurar el formulario
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelFormulario);
            this.Controls.Add(this.panelTitulo);

            // Agregar controles al panel del formulario
            this.panelFormulario.Controls.Add(this.cboEmpleado);
            this.panelFormulario.Controls.Add(this.txtUsuario);
            this.panelFormulario.Controls.Add(this.txtClave);
            this.panelFormulario.Controls.Add(this.txtConfirmarClave);
            this.panelFormulario.Controls.Add(this.dgvAsignaciones);
            this.panelFormulario.Controls.Add(this.btnAsignar);
            this.panelFormulario.Controls.Add(this.btnQuitar);
            this.panelFormulario.Controls.Add(this.btnLimpiar);
            this.panelFormulario.Controls.Add(this.btnCambiarClave);
            this.panelFormulario.Controls.Add(this.lblEmpleado);
            this.panelFormulario.Controls.Add(this.lblUsuario);
            this.panelFormulario.Controls.Add(this.lblClave);
            this.panelFormulario.Controls.Add(this.lblConfirmarClave);
        }
    }
}