using Microsoft.AspNetCore.Http;

namespace JobFinder.Common.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, IEnumerable<string>? attachments = null, IEnumerable<IFormFile>? formFiles = null);
    }
}
