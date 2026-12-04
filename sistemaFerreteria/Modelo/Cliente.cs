using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFerreteria.Modelo
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Rut { get; set; }
        public string Nombre { get; set; }

        public string Display => $"{Rut} - {Nombre}";
    }
}
