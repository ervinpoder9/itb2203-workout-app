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
            var smtpUser = _config["Smtp:User"];
            var smtpPassword = _config["Smtp:Password"];
            var host = _config["Smtp:Host"];
            var port = int.Parse(_config["Smtp:Port"] ?? "587");
            var fromName = _config["Smtp:From"] ?? "Workout App";

            if (string.IsNullOrWhiteSpace(host))
                throw new InvalidOperationException("Email config missing: Smtp:Host");
            if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
                throw new InvalidOperationException("Email config missing: Smtp:User/Password");

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPassword),
                EnableSsl = true
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(smtpUser, fromName),   // email + display name
                Subject = "Reset your password",
                Body = $"Click here to reset your password:\n{link}",
                IsBodyHtml = false
            };

            mail.To.Add(toEmail);

            await client.SendMailAsync(mail);
        }
    }
}
