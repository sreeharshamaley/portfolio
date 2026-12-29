using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Models;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers;

/// <summary>
/// Enquiries from the portfolio contact form.
/// POST is public. GET, PATCH and DELETE need the X-Admin-Key header.
/// That key is a simple shared-secret gate, not production authentication.
/// See README.md before exposing the inbox on a public domain.
/// </summary>
[ApiController]
[Route("api/enquiries")]
public class EnquiriesController : ControllerBase
{
    private static readonly string[] Types = { "Job", "Project", "General" };
    private static readonly string[] Statuses = { "New", "Read", "Archived" };

    private readonly AppDbContext _db;
    private readonly IEmailNotifier _notifier;
    private readonly IConfiguration _config;

    public EnquiriesController(AppDbContext db, IEmailNotifier notifier, IConfiguration config)
    {
        _db = db;
        _notifier = notifier;
        _config = config;
    }

    private bool IsAdmin()
    {
        var expected = _config["AdminKey"];
        if (string.IsNullOrWhiteSpace(expected))
        {
            return false;
        }

        return Request.Headers.TryGetValue("X-Admin-Key", out var provided)
            && string.Equals(provided.ToString(), expected, StringComparison.Ordinal);
    }

    private IActionResult RequireAdmin()
    {
        return Unauthorized(new { error = "Admin key required. Send the X-Admin-Key header." });
    }

    // POST /api/enquiries - public. Saves first, then tries email.
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Enquiry enquiry)
    {
        if (enquiry is null
            || string.IsNullOrWhiteSpace(enquiry.Name)
            || string.IsNullOrWhiteSpace(enquiry.Email)
            || string.IsNullOrWhiteSpace(enquiry.Message))
        {
            return BadRequest(new { error = "Name, email and message are required." });
        }

        if (!Types.Contains(enquiry.Type))
        {
            enquiry.Type = "General";
        }

        enquiry.Status = "New";
        enquiry.EmailNotificationStatus = "Pending";
        enquiry.CreatedAt = DateTime.UtcNow;

        _db.Enquiries.Add(enquiry);
        await _db.SaveChangesAsync();

        // Email must never fail the save. On failure the row stays Failed.
        var sent = await _notifier.NotifyNewEnquiryAsync(enquiry);
        enquiry.EmailNotificationStatus = sent ? "Sent" : "Failed";
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = enquiry.Id }, enquiry);
    }

    // GET /api/enquiries?type=Job&status=New - admin only, newest first.
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? type, [FromQuery] string? status)
    {
        if (!IsAdmin())
        {
            return RequireAdmin();
        }

        var query = _db.Enquiries.AsQueryable();

        if (!string.IsNullOrWhiteSpace(type) && Types.Contains(type))
        {
            query = query.Where(e => e.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(status) && Statuses.Contains(status))
        {
            query = query.Where(e => e.Status == status);
        }

        var items = await query.OrderByDescending(e => e.CreatedAt).ToListAsync();
        return Ok(items);
    }

    // GET /api/enquiries/{id} - admin only.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        if (!IsAdmin())
        {
            return RequireAdmin();
        }

        var enquiry = await _db.Enquiries.FindAsync(id);
        return enquiry is null ? NotFound() : Ok(enquiry);
    }

    // PATCH /api/enquiries/{id}/status - admin only.
    // Body: { "status": "Read" }
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdate update)
    {
        if (!IsAdmin())
        {
            return RequireAdmin();
        }

        if (update is null || !Statuses.Contains(update.Status))
        {
            return BadRequest(new { error = "Status must be New, Read or Archived." });
        }

        var enquiry = await _db.Enquiries.FindAsync(id);
        if (enquiry is null)
        {
            return NotFound();
        }

        enquiry.Status = update.Status;
        await _db.SaveChangesAsync();
        return Ok(enquiry);
    }

    // DELETE /api/enquiries/{id} - admin only.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin())
        {
            return RequireAdmin();
        }

        var enquiry = await _db.Enquiries.FindAsync(id);
        if (enquiry is null)
        {
            return NotFound();
        }

        _db.Enquiries.Remove(enquiry);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    public record StatusUpdate(string Status);
}
