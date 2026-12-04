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
using SistemaFerreteria.Modelo;

namespace SistemaFerreteria.Presentacion
{
    public partial class FrmVentas : Form
    {
        private readonly Usuario _usuarioActual;
        private readonly VentaDAO _ventaDao = new VentaDAO();
        private readonly ProductoDAO _productoDao = new ProductoDAO();
        private readonly BindingList<DetalleVenta> _carrito = new BindingList<DetalleVenta>();

        public FrmVentas(Usuario usuario)
        {
            InitializeComponent();
            _usuarioActual = usuario;
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            dgvCarrito.DataSource = _carrito;
            if (dgvCarrito.Columns["Id"] != null) dgvCarrito.Columns["Id"].Visible = false;
            if (dgvCarrito.Columns["VentaId"] != null) dgvCarrito.Columns["VentaId"].Visible = false;
            if (dgvCarrito.Columns["ProductoId"] != null) dgvCarrito.Columns["ProductoId"].Visible = false;
            ActualizarCarrito();
        }

        private void CargarCombos()
        {
            cmbCliente.DataSource = _ventaDao.ListarClientes();
            cmbCliente.DisplayMember = "Display";
            cmbCliente.ValueMember = "Id";

            cmbProducto.DataSource = _productoDao.ObtenerTodos();
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!(cmbProducto.SelectedItem is Producto prod)) return;

            int cantidad = (int)nudCantidad.Value;
            int yaEnCarrito = _carrito.Where(d => d.ProductoId == prod.Id).Sum(d => d.Cantidad);

            if (cantidad + yaEnCarrito > prod.Stock)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {prod.Stock}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Usa el método polimórfico (IVA + despacho si corresponde)
            decimal precioFinal = prod.CalcularPrecioFinal();

            var existente = _carrito.FirstOrDefault(d => d.ProductoId == prod.Id);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                _carrito.Add(new DetalleVenta
                {
                    ProductoId = prod.Id,
                    NombreProducto = prod.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = precioFinal
                });
            }

            ActualizarCarrito();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.CurrentRow?.DataBoundItem is DetalleVenta item)
            {
                _carrito.Remove(item);
                ActualizarCarrito();
            }
        }

        private void ActualizarCarrito()
        {
            dgvCarrito.Refresh();
            decimal total = _carrito.Sum(d => d.Subtotal);
            lblTotal.Text = $"Total: ${total:N0}";
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto al carrito.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var venta = new Venta
                {
                    ClienteId = (int)cmbCliente.SelectedValue,
                    Fecha = DateTime.Now,
                    Total = _carrito.Sum(d => d.Subtotal),
                    UsuarioId = _usuarioActual.Id,
                    Detalles = _carrito.ToList()
                };

                if (_ventaDao.RegistrarVenta(venta))
                {
                    MessageBox.Show("Venta registrada con éxito y stock descontado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _carrito.Clear();
                    CargarCombos(); // Refresca el stock actualizado
                    ActualizarCarrito();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}