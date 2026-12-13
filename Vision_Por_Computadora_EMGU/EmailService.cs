using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace Vision_Por_Computadora_EMGU
{
    /// <summary>
    /// Envío de imágenes capturadas por correo electrónico.
    /// Las credenciales se toman de <see cref="AppConfig.Email"/> (appsettings.local.json o variables de entorno),
    /// nunca del código fuente.
    /// </summary>
    public class EmailService
    {
        private readonly EmailSettings _settings;

        /// <summary>
        /// Crea el servicio validando que la cuenta remitente esté configurada.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Cuando falta <c>Email:SenderEmail</c> o <c>Email:SenderAppPassword</c>.
        /// </exception>
        public EmailService()
        {
            _settings = AppConfig.Email;

            if (!_settings.IsConfigured)
            {
                throw new InvalidOperationException(
                    "El envío de correo no está configurado.\n\n" +
                    $"Defina Email:SenderEmail y Email:SenderAppPassword en:\n{AppConfig.LocalConfigPath}\n\n" +
                    $"o use las variables de entorno {AppConfig.EnvironmentPrefix}Email__SenderEmail y " +
                    $"{AppConfig.EnvironmentPrefix}Email__SenderAppPassword.");
            }
        }

        /// <summary>
        /// Envía la imagen al destinatario predeterminado configurado en <c>Email:DefaultRecipient</c>.
        /// </summary>
        public Task SendCapturedImageEmailAsync(byte[] imageBytes, string imageName, DateTime captureDate)
        {
            if (string.IsNullOrWhiteSpace(_settings.DefaultRecipient))
            {
                throw new InvalidOperationException(
                    $"No hay destinatario predeterminado. Defina Email:DefaultRecipient en:\n{AppConfig.LocalConfigPath}");
            }

            return SendCapturedImageEmailAsyncToCustomEmail(
                imageBytes, imageName, captureDate, _settings.DefaultRecipient, null);
        }

        /// <summary>
        /// Envía la imagen a un destinatario específico.
        /// </summary>
        public async Task SendCapturedImageEmailAsyncToCustomEmail(byte[] imageBytes, string imageName, DateTime captureDate, string recipientEmail, string? additionalInfo = null)
        {
            try
            {
                using (var message = new MimeMessage())
                {
                    message.From.Add(new MailboxAddress("Vision por Computadora", _settings.SenderEmail));
                    message.To.Add(new MailboxAddress("Destinatario", recipientEmail));

                    string captureDateTime = $"{captureDate:dd/MM/yyyy} a las {captureDate:HH:mm:ss}";
                    message.Subject = $"Imagen capturada el {captureDateTime}";

                    var builder = new BodyBuilder();
                    string bodyText = $"Se ha capturada una imagen el {captureDateTime}.\n\nNombre: {imageName}";

                    if (!string.IsNullOrWhiteSpace(additionalInfo))
                    {
                        bodyText += additionalInfo;
                    }

                    builder.TextBody = bodyText;

                    builder.Attachments.Add(imageName, imageBytes, new ContentType("image", "png"));

                    message.Body = builder.ToMessageBody();

                    using (var client = new SmtpClient())
                    {
                        await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls);
                        await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword);
                        await client.SendAsync(message);
                        await client.DisconnectAsync(true);
                    }

                    System.Diagnostics.Debug.WriteLine($"Email enviado exitosamente a {recipientEmail}: {message.Subject}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al enviar email: {ex.Message}");
                throw;
            }
        }
    }
}
