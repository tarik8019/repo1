using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using WPF.Interfaces;

namespace WPF.Service
{

    public class EmailService : IEmailProvider
    {
        private readonly string smtpServer = "smtp.gmail.com";
        private readonly int smtpPort = 587; // 465 para SSL, 587 para TLS
        private readonly string senderEmail = "ateca.ateca.2025@gmail.com";
        private readonly string senderPassword = "kpdl bmgf ueju esmt";




        public async Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpo)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(senderEmail));
            email.To.Add(MailboxAddress.Parse(destinatario));
            email.Subject = asunto;
            email.Body = new TextPart("plain") { Text = cuerpo };

            using var smtp = new SmtpClient();

            try
            {
              
                await smtp.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(senderEmail, senderPassword);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al enviar el correo con MailKit: " + ex.Message);
            }
        }
    }

}