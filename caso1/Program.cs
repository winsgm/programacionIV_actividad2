using System;

namespace Caso1
{
    public sealed class Configuracion
    {
        private static readonly Lazy<Configuracion> _instancia =
            new Lazy<Configuracion>(() => new Configuracion());

        public static Configuracion Instancia => _instancia.Value;

        public string Sucursal { get; set; } = "Central";
        public decimal Impuesto { get; set; } = 0.13m;

        private Configuracion()
        {
            Console.WriteLine("Leyendo configuración del disco...");
        }
    }

    public class ModuloVentas
    {
        public decimal TotalConImpuesto(decimal importe)
        {
            var config = Configuracion.Instancia;
            return importe * (1 + config.Impuesto);
        }
    }

    public class ModuloReportes
    {
        public string Encabezado()
        {
            var config = Configuracion.Instancia;
            return $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
        }
    }

    public class ModuloAdministracion
    {
        public void CambiarImpuesto(decimal nuevo)
        {
            Configuracion.Instancia.Impuesto = nuevo;
        }
    }

    internal class Program
    {
        static void Main()
        {
            var ventas = new ModuloVentas();
            var reportes = new ModuloReportes();
            var administracion = new ModuloAdministracion();

            administracion.CambiarImpuesto(0.15m);

            Console.WriteLine(reportes.Encabezado());
            Console.WriteLine(ventas.TotalConImpuesto(100m));
        }
    }
}