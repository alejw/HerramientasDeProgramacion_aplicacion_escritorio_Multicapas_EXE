using System;
using System.Windows.Forms;
using Negocio;
using Entidades;

namespace Presentacion.Facturacion
{
    public class FacturasForm : Form
    {
        private readonly FacturaBLL facturaBLL = new FacturaBLL();
        private DataGridView dgvFacturas;
        private TextBox txtNumero, txtCliente, txtEmpleado, txtDescuento, txtImpuesto, txtValorTotal;
        private Button btnAgregar, btnEliminar;
        private ComboBox cboEstado;

        public FacturasForm()
        {
            Text = "Gestión de Facturas";
            Width = 600;
            Height = 400;

            // === Controles ===
            dgvFacturas = new DataGridView { Dock = DockStyle.Top, Height = 200 };

            txtNumero = new TextBox { PlaceholderText = "Número", Top = 210, Left = 20, Width = 200 };
            txtCliente = new TextBox { PlaceholderText = "ID Cliente", Top = 210, Left = 20, Width = 200 };
            txtEmpleado = new TextBox { PlaceholderText = "ID Empleado", Top = 240, Left = 20, Width = 200 };
            txtDescuento = new TextBox { PlaceholderText = "Descuento", Top = 270, Left = 20, Width = 200 };
            txtImpuesto = new TextBox { PlaceholderText = "Impuesto", Top = 300, Left = 20, Width = 200 };
            txtValorTotal = new TextBox { PlaceholderText = "Valor Total", Top = 330, Left = 20, Width = 200 };
            cboEstado = new ComboBox { Top = 360, Left = 20, Width = 200 };

            btnAgregar = new Button { Text = "Agregar", Top = 310, Left = 20 };
            btnEliminar= new Button { Text = "Eliminar",Top = 310, Left = 120 };

            btnAgregar.Click += BtnAgregar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.AddRange(new Control[] { dgvFacturas, txtNumero, txtCliente, txtEmpleado, txtDescuento, txtImpuesto, txtValorTotal, cboEstado, btnAgregar, btnEliminar });

            Load += (s, e) => CargarFacturas();
        }

        private void CargarFacturas()
        {
            dgvFacturas.DataSource = facturaBLL.ObtenerFacturas();
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text) ||
                string.IsNullOrWhiteSpace(txtEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txtValorTotal.Text))
            {
                MessageBox.Show("Los campos Cliente, Empleado y Valor Total son obligatorios.");
                return;
            }

            var fact = new Factura
            {
                DtmFecha = DateTime.Now,
                IdCliente = int.Parse(txtCliente.Text),
                IdEmpleado = int.Parse(txtEmpleado.Text),
                NumDescuento = decimal.Parse(txtDescuento.Text),
                NumImpuesto = decimal.Parse(txtImpuesto.Text),
                NumValorTotal = decimal.Parse(txtValorTotal.Text),
                IdEstado = 1, // Valor por defecto
                DtmFechaModifica = DateTime.Now,
                StrUsuarioModifica = Environment.UserName
            };

            facturaBLL.AgregarFactura(fact);
            CargarFacturas();
            LimpiarCampos();
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count == 0) return;
            var fact = (Factura)dgvFacturas.SelectedRows[0].DataBoundItem;

            facturaBLL.EliminarFactura(fact.IdFactura);
            CargarFacturas();
        }

        private void LimpiarCampos()
        {
            txtNumero.Clear();
            txtCliente.Clear();
            txtEmpleado.Clear();
            txtDescuento.Clear();
            txtImpuesto.Clear();
            txtValorTotal.Clear();
        }
    }
}
