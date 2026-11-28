using System.Net;
using System.Net.Mail;

namespace AutenticacionSegura.Services;

// Interfaz del servicio de correo
public interface IEmailService
{
    Task Enviar(string correo, string enlace);
}

// Servicio de envío de correos
public class EmailService(IConfiguration config) : IEmailService
{
    public async Task Enviar(string correo, string enlace)
    {
        var host = config["Smtp:Host"]?.Trim();
        var usuario = config["Smtp:Usuario"]?.Trim();
        // Google muestra la contraseña de aplicación agrupada con espacios.
        // Los espacios no forman parte de la contraseña SMTP real.
        var clave = config["Smtp:Clave"]?.Replace(" ", "").Trim();
        var puertoTexto = config["Smtp:Puerto"] ?? "587";

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(clave))
        {
            throw new InvalidOperationException(
                "SMTP no está configurado. Configure Smtp:Host, Smtp:Usuario y Smtp:Clave en User Secrets.");
        }

        if (!int.TryParse(puertoTexto, out var puerto))
        {
            throw new InvalidOperationException("Smtp:Puerto debe ser un número válido.");
        }

        if (!MailAddress.TryCreate(usuario, out _))
        {
            throw new InvalidOperationException("Smtp:Usuario no contiene una dirección de correo válida.");
        }

        // Configurar el servidor SMTP
        using var smtp = new SmtpClient(host, puerto)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential(
                usuario,
                clave),
            Timeout = 15000
        };

        // Preparar el mensaje
        using var mensaje = new MailMessage(
            usuario,
            correo,
            "Recuperar contraseña",
            "Abre este enlace para recuperar tu contraseña:\n\n" + enlace);

        mensaje.IsBodyHtml = false;
        mensaje.ReplyToList.Add(new MailAddress(usuario));

        // Enviar el correo
        await smtp.SendMailAsync(mensaje);
    }
}