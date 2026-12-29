using PortfolioApi.Models;

namespace PortfolioApi.Services;

/// <summary>
/// Sends the owner a notification email about a new enquiry.
/// Implementations must never throw for a missing SMTP setup; they
/// return false so the caller can record Failed and keep the enquiry.
/// </summary>
public interface IEmailNotifier
{
    Task<bool> NotifyNewEnquiryAsync(Enquiry enquiry, CancellationToken cancellationToken = default);
}
