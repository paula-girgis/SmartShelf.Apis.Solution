using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SmartShelf.Core.Interfaces;

namespace SmartShelf.Service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration configuration;

        public EmailService(IConfiguration configuration )
        {
            this.configuration = configuration;
        }
        public async Task SendMail(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentNullException(nameof(to), "Recipient email address is null or empty.");
            var client = new SmtpClient(configuration["EmailSetting:SmtpServer"])
            {
                Port = int.Parse(configuration["EmailSetting:Port"]),
                Credentials = new NetworkCredential(configuration["EmailSetting:Username"], configuration["EmailSetting:Password"]),
                EnableSsl = true
            };

            var mailMessage = new MailMessage()
            {
                From = new MailAddress(configuration["EmailSetting:From"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);
            await client.SendMailAsync(mailMessage);
        }
    }
}
