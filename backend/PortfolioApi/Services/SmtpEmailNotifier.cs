using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using PortfolioApi.Models;

namespace PortfolioApi.Services;

/// <summary>SMTP settings, bound from the "Smtp" section of appsettings.json.</summary>
public class SmtpOptions
{
    public bool Enabled { get; set; } = true;
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string NotifyTo { get; set; } = string.Empty;
}

/// <summary>
/// Sends the notification email over SMTP. Returns false (never throws)
/// when SMTP is disabled or not configured, so the enquiry save is never
/// lost because email failed.
/// </summary>
public class SmtpEmailNotifier : IEmailNotifier
{
    private readonly SmtpOptions _options;
    private readonly ILogger<SmtpEmailNotifier> _logger;

    public SmtpEmailNotifier(IOptions<SmtpOptions> options, ILogger<SmtpEmailNotifier> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<bool> NotifyNewEnquiryAsync(Enquiry enquiry, CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Email notifications are disabled; skipping notification for enquiry {Id}.", enquiry.Id);
            return false;
        }

        if (string.IsNullOrWhiteSpace(_options.Host)
            || string.IsNullOrWhiteSpace(_options.Username)
            || string.IsNullOrWhiteSpace(_options.Password)
            || _options.Password == "YOUR_GMAIL_APP_PASSWORD")
        {
            _logger.LogWarning("SMTP is not configured; skipping notification for enquiry {Id}.", enquiry.Id);
            return false;
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(_options.From, "Portfolio Website"),
                Subject = $"New {enquiry.Type} enquiry from {enquiry.Name}",
                Body = $"Name: {enquiry.Name}\n" +
                       $"Email: {enquiry.Email}\n" +
                       $"Company: {enquiry.Company ?? "-"}\n" +
                       $"Role: {enquiry.Role ?? "-"}\n" +
                       $"Type: {enquiry.Type}\n" +
                       $"Subject: {enquiry.Subject ?? "-"}\n" +
                       $"\n{enquiry.Message}\n",
                IsBodyHtml = false
            };
            message.To.Add(_options.NotifyTo);

            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                EnableSsl = _options.EnableSsl,
                Credentials = new NetworkCredential(_options.Username, _options.Password)
            };

            await client.SendMailAsync(message, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            // Email failure must never break the enquiry save.
            _logger.LogError(ex, "Failed to send notification email for enquiry {Id}.", enquiry.Id);
            return false;
        }
    }
}
