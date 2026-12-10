// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

// Program.cs
/*var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);
cemento.Vender(1);
cemento.Vender(3);

public class AreaCompras
{
    public void PedirReposicion(string producto, int stock)
        => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerente
{
    public void MostrarAlerta(string producto, int stock)
        => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
}

public class Bitacora
{
    public void Escribir(string texto)
        => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} {texto}");
}

public class Producto
{
    private readonly AreaCompras compras = new AreaCompras();
    private readonly PanelGerente panel = new PanelGerente();
    private readonly Bitacora bitacora = new Bitacora();

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Vender(int cantidad)
    {
        Stock -= cantidad;

        if (Stock < StockMinimo)
        {
            compras.PedirReposicion(Nombre, Stock);
            panel.MostrarAlerta(Nombre, Stock);
            bitacora.Escribir($"Stock bajo de {Nombre}: {Stock}");
        }
    }
}*/

//caso 3 solucionado
using System;
using System.Collections.Generic;

namespace Caso3
{
    // 1. Interfaz Observer: contrato que deben cumplir todos los interesados
    public interface IObservadorStock
    {
        void Actualizar(string producto, int stock);
    }

    // 2. Observadores concretos (incluyendo el nuevo aviso al proveedor)
    public class AreaCompras : IObservadorStock
    {
        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
    }

    public class PanelGerente : IObservadorStock
    {
        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
    }

    public class Bitacora : IObservadorStock
    {
        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} Stock bajo de {producto}: {stock}");
    }

    // Nueva clase agregada SIN modificar ni una línea de la clase Producto
    public class NotificadorProveedor : IObservadorStock
    {
        private readonly string _correoProveedor;

        public NotificadorProveedor(string correoProveedor)
        {
            _correoProveedor = correoProveedor;
        }

        public void Actualizar(string producto, int stock)
            => Console.WriteLine($"[Correo Proveedor -> {_correoProveedor}] Solicitud urgente: {producto} llegó a {stock} unidades.");
    }

    // 3. Sujeto (Observable): gestiona suscripciones y notifica cambios de estado
    public class Producto
    {
        private readonly List<IObservadorStock> _observadores = new List<IObservadorStock>();

        public string Nombre { get; }
        public int Stock { get; private set; }
        public int StockMinimo { get; }

        public Producto(string nombre, int stock, int stockMinimo)
        {
            Nombre = nombre;
            Stock = stock;
            StockMinimo = stockMinimo;
        }

        public void Suscribir(IObservadorStock observador)
        {
            if (!_observadores.Contains(observador))
            {
                _observadores.Add(observador);
            }
        }

        public void Desuscribir(IObservadorStock observador)
        {
            _observadores.Remove(observador);
        }

        private void NotificarStockBajo()
        {
            foreach (var observador in _observadores)
            {
                observador.Actualizar(Nombre, Stock);
            }
        }

        public void Vender(int cantidad)
        {
            Stock -= cantidad;
            Console.WriteLine($"Venta realizada: -{cantidad} unid. de {Nombre} (Stock actual: {Stock})");

            if (Stock < StockMinimo)
            {
                NotificarStockBajo();
            }
        }
    }

    // 4. Programa principal (demostración de extensión y desuscripción dinámica)
    internal class Program
    {
        static void Main(string[] args)
        {
            var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);

            var compras = new AreaCompras();
            var panel = new PanelGerente();
            var bitacora = new Bitacora();
            var proveedor = new NotificadorProveedor("ventas@cementosbolivia.com");

            // Suscribimos los 4 observadores
            cemento.Suscribir(compras);
            cemento.Suscribir(panel);
            cemento.Suscribir(bitacora);
            cemento.Suscribir(proveedor);

            // Primera venta: queda en 11 (sobre el mínimo de 10, no dispara alertas)
            cemento.Vender(1);
            Console.WriteLine();

            // Segunda venta: baja a 8 (dispara alertas a los 4 suscriptores)
            cemento.Vender(3);
            Console.WriteLine();

            // Cambio en ejecución: el panel del gerente deja de recibir avisos
            Console.WriteLine("--- Desuscribiendo Panel del Gerente ---");
            cemento.Desuscribir(panel);
            Console.WriteLine();

            // Tercera venta: baja a 6 (notifica solo a Compras, Bitácora y Proveedor)
            cemento.Vender(2);
        }
    }
}