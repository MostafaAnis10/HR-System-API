
namespace HR_System.BLL.Service.Abstraction
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
