// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

// Program.cs
/*var servicio = new ServicioCitas();
servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

public class ServicioCitas
{
    public void ConfirmarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue confirmada.";

        if (canal == "correo")
        {
            Console.WriteLine($"Conectando al servidor de correo...");
            Console.WriteLine($"Correo a {contacto}: {mensaje}");
        }
        else if (canal == "sms")
        {
            string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
            Console.WriteLine($"SMS a {contacto}: {corto}");
        }
        else if (canal == "whatsapp")
        {
            Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
        }
    }

    public void CancelarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue cancelada.";

        if (canal == "correo")
        {
            Console.WriteLine($"Conectando al servidor de correo...");
            Console.WriteLine($"Correo a {contacto}: {mensaje}");
        }
        else if (canal == "sms")
        {
            string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
            Console.WriteLine($"SMS a {contacto}: {corto}");
        }
        else if (canal == "whatsapp")
        {
            Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
        }
    }
}*/

//caso dos con la solucion 
using System;
using System.Collections.Generic;

namespace Caso2
{
    // 1. Producto (Interfaz común para todos los canales)
    public interface ICanalNotificacion
    {
        void Enviar(string contacto, string mensaje);
    }

    // 2. Productos Concretos (cada canal encapsula su propia lógica de formato y envío)
    public class CanalCorreo : ICanalNotificacion
    {
        public void Enviar(string contacto, string mensaje)
        {
            Console.WriteLine("Conectando al servidor de correo...");
            Console.WriteLine($"Correo a {contacto}: {mensaje}");
        }
    }

    public class CanalSms : ICanalNotificacion
    {
        public void Enviar(string contacto, string mensaje)
        {
            string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
            Console.WriteLine($"SMS a {contacto}: {corto}");
        }
    }

    public class CanalWhatsapp : ICanalNotificacion
    {
        public void Enviar(string contacto, string mensaje)
        {
            Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
        }
    }

    // Nuevo canal incorporado sin modificar ServicioCitas
    public class CanalTelegram : ICanalNotificacion
    {
        public void Enviar(string contacto, string mensaje)
        {
            Console.WriteLine($"Telegram a @{contacto}: {mensaje}");
        }
    }

    // 3. Creador Abstracto (Factory Method)
    public abstract class CreadorCanal
    {
        // Método Fábrica que implementan las subclases
        public abstract ICanalNotificacion CrearCanal();

        // Registro de fábricas disponibles para resolver por nombre sin if/else repetidos
        private static readonly Dictionary<string, Func<CreadorCanal>> _creadores =
            new Dictionary<string, Func<CreadorCanal>>(StringComparer.OrdinalIgnoreCase)
            {
                ["correo"]   = () => new CreadorCorreo(),
                ["sms"]      = () => new CreadorSms(),
                ["whatsapp"] = () => new CreadorWhatsapp(),
                ["telegram"] = () => new CreadorTelegram()
            };

        public static CreadorCanal ObtenerCreador(string canal)
        {
            if (string.IsNullOrWhiteSpace(canal) || !_creadores.TryGetValue(canal.Trim(), out var fabrica))
            {
                throw new ArgumentException($"Error: El canal de notificación '{canal}' no está soportado por el sistema.");
            }

            return fabrica();
        }
    }

    // 4. Creadores Concretos
    public class CreadorCorreo : CreadorCanal
    {
        public override ICanalNotificacion CrearCanal() => new CanalCorreo();
    }

    public class CreadorSms : CreadorCanal
    {
        public override ICanalNotificacion CrearCanal() => new CanalSms();
    }

    public class CreadorWhatsapp : CreadorCanal
    {
        public override ICanalNotificacion CrearCanal() => new CanalWhatsapp();
    }

    public class CreadorTelegram : CreadorCanal
    {
        public override ICanalNotificacion CrearCanal() => new CanalTelegram();
    }

    // 5. Servicio de negocio completamente desacoplado (sin "new" de canales ni condicionales)
    public class ServicioCitas
    {
        public void ConfirmarCita(string paciente, string contacto, string canal)
        {
            string mensaje = $"Estimado/a {paciente}, su cita fue confirmada.";
            ICanalNotificacion notificador = CreadorCanal.ObtenerCreador(canal).CrearCanal();
            notificador.Enviar(contacto, mensaje);
        }

        public void CancelarCita(string paciente, string contacto, string canal)
        {
            string mensaje = $"Estimado/a {paciente}, su cita fue cancelada.";
            ICanalNotificacion notificador = CreadorCanal.ObtenerCreador(canal).CrearCanal();
            notificador.Enviar(contacto, mensaje);
        }
    }

    // 6. Programa principal (demostración)
    internal class Program
    {
        static void Main(string[] args)
        {
            var servicio = new ServicioCitas();

            servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
            servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
            servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");

            // Prueba 1: Nuevo canal Telegram funcionando sin alterar ServicioCitas
            servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

            Console.WriteLine();

            // Prueba 2: Canal inexistente produce un error claro y controlado
            try
            {
                servicio.ConfirmarCita("Carla Méndez", "33445566", "fax");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}