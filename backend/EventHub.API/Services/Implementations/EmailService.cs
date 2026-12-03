using System.Net.Http;
using System.Net.Http.Json;
using EventHub.API.Services.Interfaces;

namespace EventHub.API.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlBody)
    {
        var apiKey = _configuration["Email:BrevoApiKey"];
        var senderEmail = _configuration["Email:SenderEmail"];
        var senderName = _configuration["Email:SenderName"]
            ?? "EventHub";

        if (string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(senderEmail))
        {
            throw new InvalidOperationException(
                "Brevo email service is not configured.");
        }

        var payload = new
        {
            sender = new
            {
                name = senderName,
                email = senderEmail
            },
            to = new[]
            {
                new
                {
                    email = toEmail
                }
            },
            subject = subject,
            htmlContent = htmlBody
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.brevo.com/v3/smtp/email");

        request.Headers.Add("api-key", apiKey);

        request.Headers.Accept.ParseAdd(
            "application/json");

        request.Content = JsonContent.Create(payload);

        using var response = await Client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Brevo email sending failed. HTTP status: " +
                $"{(int)response.StatusCode}");
        }
    }
}