using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaFerreteria.Modelo;
using System;

namespace SistemaFerreteria.Tests
{
    [TestClass]
    public class ProductoTests
    {
        [TestMethod]
        public void Herramienta_CalcularPrecioFinal_AplicaIva19PorCiento()
        {
            // Preparar
            Herramienta taladro = new Herramienta
            {
                Codigo = "H001",
                Nombre = "Taladro Percutor",
                PrecioNeto = 10000m,
                Stock = 5,
                Marca = "Bosch",
                MesesGarantia = 12
            };

            // Actuar
            decimal precioFinal = taladro.CalcularPrecioFinal();

            // Verificar (10.000 * 1.19 = 11.900)
            Assert.AreEqual(11900m, precioFinal);
        }

        [TestMethod]
        public void Material_CalcularPrecioFinal_ConDespacho_SumaIvaYFlete()
        {
            // Preparar
            Material cemento = new Material
            {
                Codigo = "M001",
                Nombre = "Cemento 25kg",
                PrecioNeto = 10000m,
                Stock = 20,
                UnidadMedida = "Saco",
                RequiereDespacho = true
            };

            // Actuar
            decimal precioFinal = cemento.CalcularPrecioFinal();

            // Verificar (10.000 * 1.19 + 5.000 de flete = 16.900)
            Assert.AreEqual(16900m, precioFinal);
        }

        [TestMethod]
        public void Material_CalcularPrecioFinal_SinDespacho_SoloAplicaIva()
        {
            // Preparar
            Material clavos = new Material
            {
                Codigo = "M002",
                Nombre = "Clavos 2 pulgadas",
                PrecioNeto = 2000m,
                Stock = 50,
                UnidadMedida = "Kg",
                RequiereDespacho = false
            };

            // Actuar
            decimal precioFinal = clavos.CalcularPrecioFinal();

            // Verificar (2.000 * 1.19 = 2.380)
            Assert.AreEqual(2380m, precioFinal);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Producto_PrecioNetoNegativo_LanzaArgumentException()
        {
            // Preparar
            Herramienta martillo = new Herramienta();

            // Actuar (debe lanzar ArgumentException por validación en el setter)
            martillo.PrecioNeto = -500m;
        }
    }
}
