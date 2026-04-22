using JobFinder.Common.Services.Interfaces;
using JobFinder.Common.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace JobFinder.Common.Services.Implmentations
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _emailSettings = settings.Value;
        }


        /// <summary>
        /// Sends an email to the specified recipient with the given subject and body, optionally including file attachments from both file paths and form files. The method uses SMTP settings configured in the EmailSettings class to establish a connection to the email server and send the message.
        /// </summary>
        /// <param name="to"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        /// <param name="attachments"></param>
        /// <param name="formFiles"></param>
        /// <returns></returns>
        public async Task SendEmailAsync(string to, string subject, string body, IEnumerable<string>? attachments = null, IEnumerable<IFormFile>? formFiles = null)
        {
            var smtpClient = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
            {
                Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.FromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(to);

            if (attachments is not null && attachments.Any())
            {
                foreach (var attachment in attachments)
                {
                    mailMessage.Attachments.Add(new Attachment(attachment));
                }
            }

            if (formFiles is not null && formFiles.Any())
            {
                foreach (var formFile in formFiles)
                {
                    if (formFile.Length > 0)
                    {
                        var stream = formFile.OpenReadStream();
                        mailMessage.Attachments.Add(new Attachment(stream, formFile.FileName));
                    }
                }
            }

            smtpClient.Send(mailMessage);
        }
    }
}
