using System;
using System.Windows.Forms;
using Negocio;

namespace Presentacion.Facturacion
{
    public class InformesForm : Form
    {
        private readonly FacturaBLL facturaBLL = new FacturaBLL();

        private ComboBox cmbInforme, cmbOrdenar;
        private RadioButton rbPantalla, rbPdf, rbExcel;
        private DateTimePicker dtpInicio, dtpFinal;
        private DataGridView dgvResultados;
        private Button btnGenerar;

        public InformesForm()
        {
            Text = "Informes de Facturación";
            Width = 800;
            Height = 600;

            cmbInforme = new ComboBox { Top = 20, Left = 20, Width = 200 };
            cmbOrdenar = new ComboBox { Top = 50, Left = 20, Width = 200 };

            rbPantalla = new RadioButton { Text = "Pantalla", Top = 80, Left = 20, Checked = true };
            rbPdf = new RadioButton { Text = "PDF", Top = 80, Left = 120 };
            rbExcel = new RadioButton { Text = "Excel", Top = 80, Left = 200 };

            dtpInicio = new DateTimePicker { Top = 110, Left = 20, Width = 200 };
            dtpFinal = new DateTimePicker { Top = 110, Left = 240, Width = 200 };

            btnGenerar = new Button { Text = "Generar Informe", Top = 150, Left = 20 };

            dgvResultados = new DataGridView { Dock = DockStyle.Bottom, Height = 300 };

            Controls.AddRange(new Control[] { cmbInforme, cmbOrdenar, rbPantalla, rbPdf, rbExcel, dtpInicio, dtpFinal, btnGenerar, dgvResultados });

            Load += (s, e) => ConfigurarFormulario();
            btnGenerar.Click += BtnGenerar_Click;
        }

        private void ConfigurarFormulario()
        {
            cmbInforme.Items.AddRange(new string[] { "Ventas", "Clientes", "Productos" });
            cmbInforme.SelectedIndex = 0;

            cmbOrdenar.Items.AddRange(new string[] { "Fecha", "Cliente", "Producto" });
            cmbOrdenar.SelectedIndex = 0;
        }

        private void BtnGenerar_Click(object? sender, EventArgs e)
        {
            dgvResultados.DataSource = facturaBLL.ObtenerFacturasPorRango(dtpInicio.Value, dtpFinal.Value);

            MessageBox.Show(
                $"Informe generado: {cmbInforme.Text}\n" +
                $"Ordenado por: {cmbOrdenar.Text}\n" +
                $"Rango: {dtpInicio.Value:dd/MM/yyyy} - {dtpFinal.Value:dd/MM/yyyy}\n" +
                $"Salida: {(rbPantalla.Checked ? "Pantalla" : rbPdf.Checked ? "PDF" : "Excel")}",
                "Informe generado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
