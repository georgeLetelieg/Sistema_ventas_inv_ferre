using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaFerreteria.Datos;
using SistemaFerreteria.Utilidades;

namespace SistemaFerreteria.Presentacion
{
    public partial class FrmHistorialVentas : Form
    {
        private readonly VentaDAO _ventaDao = new VentaDAO();

        public FrmHistorialVentas()
        {
            InitializeComponent();
        }

        private void FrmHistorialVentas_Load(object sender, EventArgs e)
        {
            try
            {
                cmbClienteFiltro.DataSource = _ventaDao.ListarClientes();
                cmbClienteFiltro.DisplayMember = "Display";
                cmbClienteFiltro.ValueMember = "Id";

                CargarHistorial(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el historial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarHistorial(int? clienteId)
        {
            DataTable dt = _ventaDao.ListarHistorialVentas(clienteId);
            dgvHistorial.DataSource = dt;

            decimal sumaTotal = 0;
            foreach (DataRow fila in dt.Rows)
            {
                sumaTotal += Convert.ToDecimal(fila["Total ($)"]);
            }

            lblResumen.Text = $"Ventas encontradas: {dt.Rows.Count} | Total acumulado: ${sumaTotal:N0}";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (cmbClienteFiltro.SelectedValue == null) return;

            try
            {
                int clienteId = (int)cmbClienteFiltro.SelectedValue;
                CargarHistorial(clienteId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            try
            {
                CargarHistorial(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar todas las ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (dgvHistorial.Rows.Count == 0)
            {
                MessageBox.Show("No hay ventas para exportar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo CSV (*.csv)|*.csv";
                sfd.FileName = $"Historial_Ventas_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportadorCsv.ExportarDataGridView(dgvHistorial, sfd.FileName);
                        MessageBox.Show("Archivo CSV exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al exportar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
