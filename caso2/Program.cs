using System;
using System.Collections.Generic;

namespace Caso2
{
    public interface ICanalNotificacion
    {
        void Enviar(string contacto, string mensaje);
    }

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

    public class CanalWhatsApp : ICanalNotificacion
    {
        public void Enviar(string contacto, string mensaje)
        {
            Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
        }
    }

    public class CanalTelegram : ICanalNotificacion
    {
        public void Enviar(string contacto, string mensaje)
        {
            Console.WriteLine($"Telegram a @{contacto}: {mensaje}");
        }
    }

    public class ServicioCitas
    {
        private readonly IDictionary<string, ICanalNotificacion> _canales;

        public ServicioCitas(IDictionary<string, ICanalNotificacion> canales)
        {
            _canales = canales ?? throw new ArgumentNullException(nameof(canales));
        }

        private ICanalNotificacion ObtenerCanal(string canal)
        {
            if (string.IsNullOrWhiteSpace(canal) ||
                !_canales.TryGetValue(canal.ToLower(), out var estrategia))
            {
                throw new ArgumentException($"Error: El canal '{canal}' no existe o no está soportado.");
            }
            return estrategia;
        }

        public void ConfirmarCita(string paciente, string contacto, string canal)
        {
            string mensaje = $"Estimado/a {paciente}, su cita fue confirmada.";
            ObtenerCanal(canal).Enviar(contacto, mensaje);
        }

        public void CancelarCita(string paciente, string contacto, string canal)
        {
            string mensaje = $"Estimado/a {paciente}, su cita fue cancelada.";
            ObtenerCanal(canal).Enviar(contacto, mensaje);
        }
    }

    internal class Program
    {
        static void Main()
        {
            var canales = new Dictionary<string, ICanalNotificacion>
            {
                { "correo", new CanalCorreo() },
                { "sms", new CanalSms() },
                { "whatsapp", new CanalWhatsApp() },
                { "telegram", new CanalTelegram() }
            };

            var servicio = new ServicioCitas(canales);

            servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
            servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
            servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
            servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

            try
            {
                servicio.ConfirmarCita("Carlos Méndez", "carlos_m", "fax");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}