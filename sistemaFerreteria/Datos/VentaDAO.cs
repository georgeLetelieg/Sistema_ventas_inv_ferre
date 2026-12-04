using MySql.Data.MySqlClient;
using SistemaFerreteria.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFerreteria.Datos
{
    public class VentaDAO
    {
        public List<Cliente> ListarClientes()
        {
            var lista = new List<Cliente>();
            string sql = "SELECT id, rut, nombre FROM clientes ORDER BY nombre";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Cliente
                        {
                            Id = reader.GetInt32("id"),
                            Rut = reader.GetString("rut"),
                            Nombre = reader.GetString("nombre")
                        });
                    }
                }
            }
            return lista;
        }

        public DataTable ListarHistorialVentas(int? clienteId = null)
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT v.id AS 'N° Venta',
                          v.fecha AS 'Fecha',
                          c.nombre AS 'Cliente',
                          u.username AS 'Vendedor',
                          v.total AS 'Total ($)'
                   FROM ventas v
                   INNER JOIN clientes c ON v.cliente_id = c.id
                   INNER JOIN usuarios u ON v.usuario_id = u.id";

            if (clienteId.HasValue && clienteId.Value > 0)
            {
                sql += " WHERE v.cliente_id = @clienteId";
            }

            sql += " ORDER BY v.fecha DESC";

            using (MySqlConnection cn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(sql, cn))
            {
                if (clienteId.HasValue && clienteId.Value > 0)
                {
                    cmd.Parameters.AddWithValue("@clienteId", clienteId.Value);
                }

                cn.Open();
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    dt.Load(dr);
                }
            }

            return dt;
        }

        public bool RegistrarVenta(Venta venta)
        {
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                using (MySqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insertar cabecera de venta
                        string sqlVenta = @"INSERT INTO ventas (cliente_id, fecha, total, usuario_id)
                                            VALUES (@clienteId, @fecha, @total, @usuarioId);
                                            SELECT LAST_INSERT_ID();";

                        int ventaId;
                        using (MySqlCommand cmdVenta = new MySqlCommand(sqlVenta, conn, tx))
                        {
                            cmdVenta.Parameters.AddWithValue("@clienteId", venta.ClienteId);
                            cmdVenta.Parameters.AddWithValue("@fecha", venta.Fecha);
                            cmdVenta.Parameters.AddWithValue("@total", venta.Total);
                            cmdVenta.Parameters.AddWithValue("@usuarioId", venta.UsuarioId);
                            ventaId = Convert.ToInt32(cmdVenta.ExecuteScalar());
                        }

                        // 2. Insertar detalles y descontar stock
                        string sqlDetalle = @"INSERT INTO detalle_ventas (venta_id, producto_id, cantidad, precio_unitario, subtotal)
                                              VALUES (@ventaId, @productoId, @cantidad, @precioUnitario, @subtotal)";

                        string sqlStock = @"UPDATE productos 
                                            SET stock = stock - @cantidad 
                                            WHERE id = @productoId AND stock >= @cantidad";

                        foreach (var det in venta.Detalles)
                        {
                            using (MySqlCommand cmdDet = new MySqlCommand(sqlDetalle, conn, tx))
                            {
                                cmdDet.Parameters.AddWithValue("@ventaId", ventaId);
                                cmdDet.Parameters.AddWithValue("@productoId", det.ProductoId);
                                cmdDet.Parameters.AddWithValue("@cantidad", det.Cantidad);
                                cmdDet.Parameters.AddWithValue("@precioUnitario", det.PrecioUnitario);
                                cmdDet.Parameters.AddWithValue("@subtotal", det.Subtotal);
                                cmdDet.ExecuteNonQuery();
                            }

                            using (MySqlCommand cmdStock = new MySqlCommand(sqlStock, conn, tx))
                            {
                                cmdStock.Parameters.AddWithValue("@cantidad", det.Cantidad);
                                cmdStock.Parameters.AddWithValue("@productoId", det.ProductoId);

                                if (cmdStock.ExecuteNonQuery() == 0)
                                    throw new Exception($"Stock insuficiente para el producto: {det.NombreProducto}");
                            }
                        }

                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
