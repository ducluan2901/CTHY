using System.Net;
using System.Net.Mail;
using CongthuongHY.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CongthuongHY.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public bool IsConfigured => !string.IsNullOrEmpty(_config["Email:SmtpHost"]);

    public async Task<bool> SendAsync(string to, string subject, string htmlBody)
    {
        var host = _config["Email:SmtpHost"];
        if (string.IsNullOrEmpty(host))
        {
            _logger.LogWarning("Email chưa được cấu hình — bỏ qua gửi đến {To}", to);
            return false;
        }

        try
        {
            int port = int.TryParse(_config["Email:SmtpPort"], out var p) ? p : 587;
            bool ssl  = _config["Email:UseSsl"] == "true";
            var from      = _config["Email:FromAddress"] ?? "noreply@congthuong.gov.vn";
            var fromName  = _config["Email:FromName"]    ?? "CSDL Công thương Hưng Yên";
            var smtpUser  = _config["Email:SmtpUser"];
            var smtpPass  = _config["Email:SmtpPass"];

            using var client = new SmtpClient(host, port) { EnableSsl = ssl };
            if (!string.IsNullOrEmpty(smtpUser))
                client.Credentials = new NetworkCredential(smtpUser, smtpPass);

            var msg = new MailMessage
            {
                From       = new MailAddress(from, fromName),
                Subject    = subject,
                Body       = htmlBody,
                IsBodyHtml = true
            };
            msg.To.Add(to);

            await client.SendMailAsync(msg);
            _logger.LogInformation("Email gửi thành công → {To}: {Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gửi email thất bại → {To}", to);
            return false;
        }
    }
}
