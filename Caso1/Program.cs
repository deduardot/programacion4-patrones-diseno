// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

// Program.cs
/*var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

administracion.CambiarImpuesto(0.15m);

Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

public class Configuracion
{
    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    public Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}

public class ModuloVentas
{
    private readonly Configuracion config = new Configuracion();

    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private readonly Configuracion config = new Configuracion();

    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private readonly Configuracion config = new Configuracion();

    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}*/

//Nuevo codigo con patrones de diseño
using System;

namespace Caso1
{
    // 1. Clase Singleton: garantiza una única instancia compartida en memoria
    public sealed class Configuracion
    {
        private static Configuracion? _instancia;
        private static readonly object _bloqueo = new object();

        public string Sucursal { get; set; } = "Central";
        public decimal Impuesto { get; set; } = 0.13m;

        // Constructor privado: nadie fuera de esta clase puede hacer "new Configuracion()"
        private Configuracion()
        {
            Console.WriteLine("Leyendo configuración del disco...");
        }

        // Punto de acceso global (Thread-Safe)
        public static Configuracion Instancia
        {
            get
            {
                if (_instancia is null)
                {
                    lock (_bloqueo)
                    {
                        _instancia ??= new Configuracion();
                    }
                }
                return _instancia;
            }
        }
    }

    // 2. Módulos consumidores que acceden a la instancia única
    public class ModuloVentas
    {
        public decimal TotalConImpuesto(decimal importe)
            => importe * (1 + Configuracion.Instancia.Impuesto);
    }

    public class ModuloReportes
    {
        public string Encabezado()
            => $"Sucursal {Configuracion.Instancia.Sucursal} - impuesto {Configuracion.Instancia.Impuesto:P0}";
    }

    public class ModuloAdministracion
    {
        public void CambiarImpuesto(decimal nuevo)
            => Configuracion.Instancia.Impuesto = nuevo;
    }

    // 3. Programa principal (demostración)
    internal class Program
    {
        static void Main(string[] args)
        {
            var ventas = new ModuloVentas();
            var reportes = new ModuloReportes();
            var administracion = new ModuloAdministracion();

            // Administración modifica el impuesto global de 13 % a 15 %
            administracion.CambiarImpuesto(0.15m);

            // Reportes y Ventas reflejan el cambio automáticamente sin comunicarse entre sí
            Console.WriteLine(reportes.Encabezado());
            Console.WriteLine($"Total venta con impuesto: {ventas.TotalConImpuesto(100m):F2}");
        }
    }
}