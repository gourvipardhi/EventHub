
using System.Net;
using System.Net.Mail;
using EventHub.API.Services.Interfaces;

namespace EventHub.API.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlBody)
    {
        var host = _configuration["Email:Host"];
        var senderEmail = _configuration["Email:SenderEmail"];
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];

        var senderName = _configuration["Email:SenderName"]
            ?? "EventHub";

        var port = int.TryParse(
            _configuration["Email:Port"],
            out var configuredPort)
            ? configuredPort : 587;

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(senderEmail) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Email service is not configured.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(senderEmail, senderName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        message.To.Add(toEmail);

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(
                username, password)
        };

        await client.SendMailAsync(message);
    }
}
