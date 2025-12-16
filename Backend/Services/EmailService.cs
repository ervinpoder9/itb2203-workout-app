using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace WorkoutREST.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendResetLink(string toEmail, string link)
        {
            var smtpUser = _config["SMTP_USER"];
            var smtpPassword = _config["SMTP_PASSWORD"];

            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPassword),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(smtpUser),
                Subject = "Reset your password",
                Body = $"Click here to reset your password:\n{link}"
            };

            mail.To.Add(toEmail);

            await client.SendMailAsync(mail);
        }
    }
}
