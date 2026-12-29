# Architecture

## Layered diagram

```
  Visitor (browser)
        |
        v
  Angular 18 frontend (light mode only)
    - Hero: domino animation (CSS)
    - Case studies, Skills tabs, Experience
    - Contact form  -> POST /api/enquiries
    - Inbox page    -> GET /api/enquiries (X-Admin-Key)
        |
        | HTTP / JSON
        v
  ASP.NET Core 8 Web API (PortfolioApi)
    - Controllers/EnquiriesController.cs
    - Services/IEmailNotifier.cs + SmtpEmailNotifier.cs
    - CORS: http://localhost:4200 (dev)
        |
        | Entity Framework Core
        v
  SQL Server (PortfolioDb)
    - Enquiries table
```

## Endpoints

| Method | Route                          | Auth            | Purpose |
| ------ | ------------------------------ | --------------- | ------- |
| POST   | /api/enquiries                 | Public          | Save an enquiry, then send email notification |
| GET    | /api/enquiries?type=&status=   | X-Admin-Key     | List newest first, filtered |
| GET    | /api/enquiries/{id}            | X-Admin-Key     | One enquiry |
| PATCH  | /api/enquiries/{id}/status     | X-Admin-Key     | Set Status to New / Read / Archived |
| DELETE | /api/enquiries/{id}            | X-Admin-Key     | Delete one enquiry |

## Enquiries table schema

| Column                  | Type            | Notes |
| ----------------------- | --------------- | ----- |
| Id                      | int, identity   | Primary key |
| Name                    | nvarchar(100)   | Required |
| Email                   | nvarchar(200)   | Required |
| Company                 | nvarchar(200)   | Nullable |
| Role                    | nvarchar(200)   | Nullable |
| Type                    | nvarchar(20)    | Job / Project / General |
| Subject                 | nvarchar(200)   | Nullable |
| Message                 | nvarchar(max)   | Required |
| Status                  | nvarchar(20)    | New / Read / Archived, default New |
| EmailNotificationStatus | nvarchar(20)    | Pending / Sent / Failed, default Pending |
| CreatedAt               | datetime2       | UTC, default SYSUTCDATETIME() |

Indexes: `IX_Enquiries_CreatedAt` (CreatedAt DESC), `IX_Enquiries_Status`
(Status, CreatedAt DESC).

## Inbox flow

1. Visitor fills the contact form and submits.
2. Angular posts to `POST /api/enquiries`. It shows "Message received"
   only after a 2xx response. A network or server error shows an honest
   error message instead.
3. The API validates the payload, saves the row with Status = New and
   EmailNotificationStatus = Pending.
4. The API then tries to send the notification email to
   msreeharsha4@gmail.com (SMTP settings in appsettings.json). On success the
   row becomes Sent, on failure Failed. The save is never rolled back
   because email failed.
5. Sree opens `/inbox`, enters the admin key, and sees the list newest
   first, with type and status filters and counts, the notification status
   per row, and a mailto reply link.
6. Sree marks rows Read or Archived, or deletes them.

## Honest limitations

- The admin key (`X-Admin-Key`) is a simple shared-secret gate, not
  production authentication. Replace it with proper login before exposing
  the inbox on a public domain.
- Email uses plain SMTP. Gmail needs an app password (see README).
  If SMTP is not configured, notifications stay Pending and the inbox
  still works.
- The Muse-hosted version of this site used a different (TypeScript)
  runtime. This package is the portable Angular + .NET + SQL Server
  version, written to run locally and in Antigravity.
