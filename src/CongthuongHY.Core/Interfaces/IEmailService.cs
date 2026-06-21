namespace CongthuongHY.Core.Interfaces;

public interface IEmailService
{
    bool IsConfigured { get; }
    Task<bool> SendAsync(string to, string subject, string htmlBody);
}
