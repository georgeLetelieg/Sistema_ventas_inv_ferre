using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace SistemaFerreteria.Utilidades
{
    public static class ExportadorCsv
    {
        public static void ExportarDataGridView(DataGridView dgv, string rutaArchivo)
        {
            // UTF-8 con BOM y punto y coma para que Excel en español abra tildes y columnas bien
            StringBuilder sb = new StringBuilder();

            // Encabezados
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                if (!dgv.Columns[i].Visible) continue;
                sb.Append(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1) sb.Append(";");
            }
            sb.AppendLine();

            // Filas
            foreach (DataGridViewRow fila in dgv.Rows)
            {
                if (fila.IsNewRow) continue;

                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (!dgv.Columns[i].Visible) continue;
                    string valor = fila.Cells[i].Value?.ToString() ?? "";
                    valor = valor.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
                    sb.Append(valor);
                    if (i < dgv.Columns.Count - 1) sb.Append(";");
                }
                sb.AppendLine();
            }

            File.WriteAllText(rutaArchivo, sb.ToString(), new UTF8Encoding(true));
        }
    }
}