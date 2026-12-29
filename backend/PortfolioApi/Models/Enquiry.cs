namespace PortfolioApi.Models;

/// <summary>One enquiry from the portfolio contact form.</summary>
public class Enquiry
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Company { get; set; }

    public string? Role { get; set; }

    /// <summary>Job, Project or General.</summary>
    public string Type { get; set; } = "General";

    public string? Subject { get; set; }

    public string Message { get; set; } = string.Empty;

    /// <summary>New, Read or Archived. Default New.</summary>
    public string Status { get; set; } = "New";

    /// <summary>Pending, Sent or Failed. Default Pending.</summary>
    public string EmailNotificationStatus { get; set; } = "Pending";

    /// <summary>UTC time the enquiry was saved.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
