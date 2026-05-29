using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace Vision_Por_Computadora_EMGU
{
    public class EmailService
    {
        private const string SenderEmail = "hernandezcamachojuanfrancisco@gmail.com";
        private const string AppPassword = "dkywufhsmgynwfzc";
        private const string SmtpServer = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const string DefaultRecipientEmail = "juanhdzcam11@gmail.com";

        public async Task SendCapturedImageEmailAsync(byte[] imageBytes, string imageName, DateTime captureDate)
        {
            await SendCapturedImageEmailAsyncToCustomEmail(imageBytes, imageName, captureDate, DefaultRecipientEmail, null);
        }

        public async Task SendCapturedImageEmailAsyncToCustomEmail(byte[] imageBytes, string imageName, DateTime captureDate, string recipientEmail, string? additionalInfo = null)
        {
            try
            {
                using (var message = new MimeMessage())
                {
                    message.From.Add(new MailboxAddress("Vision por Computadora", SenderEmail));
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
                        await client.ConnectAsync(SmtpServer, SmtpPort, SecureSocketOptions.StartTls);
                        await client.AuthenticateAsync(SenderEmail, AppPassword);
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
