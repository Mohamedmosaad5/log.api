
using System.Net;
using System.Net.Mail;
using System.Text;

namespace log.api.Services
{
    public class EmailService : IEmailService
    {
        public readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtp = new SmtpClient
            {
                Host = _configuration["EmailSetting:Host"],
                Port = int.Parse(_configuration["EmailSetting:Port"]),
                EnableSsl = true,
                Credentials = new NetworkCredential(
              _configuration["EmailSetting:Username"],
              _configuration["EmailSetting:Password"]

          )
            };
            var mail = new MailMessage
            {
                From = new MailAddress(_configuration["EmailSetting:Username"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);

            await smtp.SendMailAsync(mail);

        }

      
    }
}
