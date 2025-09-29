using System;
using System.Drawing;
using System.Windows.Forms;
using Negocio;
using Timer = System.Windows.Forms.Timer;

using Entidades;
using Pantallas_Sistema_facturación;  // Agregar esta línea

namespace Presentacion
{
    public partial class LoginForm : Form  // Agregar partial
    {
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private Button btnLogin, btnSalir, btnEye;
        private Panel card;
        private ErrorProvider errorProvider;
        private System.Windows.Forms.Timer revealTimer;  // Especificar el tipo completo
        private bool eyeUsedOnce = false;

        private SeguridadBLL seguridadBLL = new SeguridadBLL();

        public LoginForm()
        {
            // Configuración de ventana
            Text = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 300);
            BackColor = Color.FromArgb(38, 41, 45);

            card = new Panel
            {
                Width = 360, Height = 220,
                BackColor = Color.FromArgb(45, 48, 52),
                Left = (ClientSize.Width - 360) / 2,
                Top = (ClientSize.Height - 220) / 2,
                Padding = new Padding(20)
            };
            Controls.Add(card);

            var lblTitulo = new Label
            {
                Text = "Inicio de sesión",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI Semibold", 14f),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblTitulo);

            var lblUsuario = new Label { Text = "Usuario", Left = 10, Top = 56, Width = 90, ForeColor = Color.Gainsboro };
            txtUsuario = new TextBox { Left = 110, Top = 52, Width = 220, BackColor = Color.FromArgb(60, 63, 65), ForeColor = Color.White };

            var lblContraseña = new Label { Text = "Contraseña", Left = 10, Top = 100, Width = 90, ForeColor = Color.Gainsboro };
            txtContraseña = new TextBox { Left = 110, Top = 96, Width = 220, UseSystemPasswordChar = true, BackColor = Color.FromArgb(60, 63, 65), ForeColor = Color.White };

            btnEye = new Button { Left = 335, Top = 95, Width = 24, Height = 24, FlatStyle = FlatStyle.Flat, Text = "👁", Font = new Font(Font.FontFamily, 10f), BackColor = Color.FromArgb(60, 63, 65), ForeColor = Color.White };
            btnEye.FlatAppearance.BorderSize = 0;
            btnEye.Click += (s, e) => RevealPasswordOnce();

            btnLogin = new Button { Text = "Ingresar", Left = 110, Top = 150, Width = 110, Height = 36, BackColor = Color.FromArgb(57, 121, 199), ForeColor = Color.White };
            btnLogin.Click += BtnLogin_Click;

            btnSalir = new Button { Text = "Salir", Left = 230, Top = 150, Width = 100, Height = 36, BackColor = Color.FromArgb(80, 83, 88), ForeColor = Color.White };
            btnSalir.Click += (s, e) => Close();

            errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
            revealTimer = new Timer { Interval = 2000 };
            revealTimer.Tick += (s, e) => { revealTimer.Stop(); txtContraseña.UseSystemPasswordChar = true; btnEye.Enabled = false; btnEye.Text = "✓"; };

            card.Controls.Add(lblUsuario);
            card.Controls.Add(txtUsuario);
            card.Controls.Add(lblContraseña);
            card.Controls.Add(txtContraseña);
            card.Controls.Add(btnEye);
            card.Controls.Add(btnLogin);
            card.Controls.Add(btnSalir);
        }

        private void RevealPasswordOnce()
        {
            if (eyeUsedOnce) return;
            eyeUsedOnce = true;
            txtContraseña.UseSystemPasswordChar = false;
            revealTimer.Start();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña.");
                return;
            }

            bool valido = seguridadBLL.ValidarUsuario(txtUsuario.Text, txtContraseña.Text);
            if (valido)
            {
                Hide();
                using (var main = new MainForm())
                    main.ShowDialog(this);
                Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContraseña.SelectAll();
                txtContraseña.Focus();
            }
        }
    }
}
