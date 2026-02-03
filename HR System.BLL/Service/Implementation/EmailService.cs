using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace HR_System.BLL.Service.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration configuration;

        public EmailService(IConfiguration  configuration)
        {
            this.configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var email = configuration["EmailConfiguration:Email"];
            var password = configuration["EmailConfiguration:Password"];
            var host = configuration["EmailConfiguration:Host"];
            var port = int.Parse(configuration["EmailConfiguration:Port"]);

            using var smtpClient = new SmtpClient(host, port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(email, password)
            };

            var message = new MailMessage(email!, to, subject, body) { IsBodyHtml = true };
            await smtpClient.SendMailAsync(message);
        }
    }
}
