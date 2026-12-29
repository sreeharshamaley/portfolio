# Sree Harsha Male - Portfolio Website

Business Analyst portfolio for Sree Harsha Male (Hyderabad, India).
Angular 18 frontend, ASP.NET Core 8 Web API backend, SQL Server database.

## What is inside

```
portfolio-code/
  README.md                 This file
  ARCHITECTURE.md           Layered architecture, endpoints, schema, inbox flow
  .gitignore
  frontend/                 Angular 18 app (standalone components)
    package.json
    angular.json
    tsconfig.json
    src/main.ts
    src/app/                App component, config, services, components
    src/environments/       environment.ts / environment.prod.ts
  backend/PortfolioApi/     ASP.NET Core 8 Web API
    PortfolioApi.csproj
    Program.cs
    appsettings.json
    appsettings.Development.json
    Models/Enquiry.cs
    Data/AppDbContext.cs
    Services/IEmailNotifier.cs
    Services/SmtpEmailNotifier.cs
    Controllers/EnquiriesController.cs
  database/
    01-create-database.sql  CREATE DATABASE PortfolioDb + Enquiries table + samples
```

## Features

- Light mode only, sticky-note Kanban theme (To Do / In Progress / In Review / Done).
- Hero domino animation: Backlog, Sprint plan, User story, Standup, Build, UAT,
  Review, Release topple one after another, then stand back up and repeat.
- Case studies in industry terms only (no client names): Medical Record Retrieval,
  Life Care Planning, Supplier Quality Audit, and PRAGATI stage-gate software.
- Skills in tabs: Business Analysis, Data & SQL, API & Integration, Agile & Tools.
- Contact form: posts to the API and shows success only after a 2xx response.
  A "Copied" message is shown only after the copy is verified.
- Inbox at `/inbox`: owner-only, lists enquiries newest first, filters by type
  (Job / Project / General) and status (New / Read / Archived) with counts,
  mark read / archived, delete, email notification status per row, mailto reply.

## Prerequisites

- Node.js 20+ and npm
- .NET 8 SDK
- SQL Server (Express or Developer) + SQL Server Management Studio (SSMS)
- Google Antigravity (or VS Code) to open the folder

## How to open in Antigravity

1. Unzip `portfolio-code.zip` to a folder, e.g. `C:\Projects\portfolio-code`.
2. In Antigravity: File > Open Folder, select `portfolio-code`.
3. Open a terminal in Antigravity (or use its built-in terminal).

## 1. Database (run once)

Open SSMS, connect to your SQL Server instance (usually `localhost` or
`localhost\SQLEXPRESS`), open `database/01-create-database.sql` and execute it.
It creates the `PortfolioDb` database and the `Enquiries` table, plus two sample
rows clearly marked as samples. Delete the sample rows before going live:

```sql
DELETE FROM Enquiries WHERE Email LIKE '%example.com';
```

## 2. Backend (terminal 1)

```bash
cd backend/PortfolioApi
dotnet restore
dotnet run
```

The API listens on `http://localhost:5000` (see `appsettings.json`).
Swagger UI is available at `http://localhost:5000/swagger` in Development.

Edit the connection string in `appsettings.json` if your SQL Server is not
the local default:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

For SQL Server Express use `Server=localhost\\SQLEXPRESS;...`.
For SQL authentication use
`Server=localhost;Database=PortfolioDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True`
and never commit a real password to source control.

## 3. Frontend (terminal 2)

```bash
cd frontend
npm install
ng serve
```

Open `http://localhost:4200`. The app calls the API at
`http://localhost:5000/api` (see `src/environments/environment.ts`).
For a production build: `ng build` (output in `frontend/dist/`).

## Email notifications

Notifications are sent from the API after an enquiry is saved. If sending
fails, the enquiry is still saved and its `EmailNotificationStatus` becomes
`Failed` (never the other way round).

Configure SMTP in `backend/PortfolioApi/appsettings.json`:

```json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "EnableSsl": true,
  "Username": "msreeharsha4@gmail.com",
  "Password": "YOUR_GMAIL_APP_PASSWORD",
  "From": "msreeharsha4@gmail.com",
  "NotifyTo": "msreeharsha4@gmail.com"
}
```

Gmail app password steps:

1. Google Account > Security > turn on 2-Step Verification.
2. Security > App passwords > create one for "Mail".
3. Paste the 16-character app password as `Smtp:Password`. Never use your
   normal Gmail password here, and never commit it to source control.
   Prefer a user secret or environment variable in production
   (`dotnet user-secrets` or `Smtp__Password`).

To disable email entirely, set `Smtp:Enabled` to `false`. Enquiries will
still be saved, with status `Pending`.

## Inbox admin key

The inbox (GET / PATCH / DELETE) is guarded by a simple admin key header,
`X-Admin-Key`. Set it in `appsettings.json`:

```json
"AdminKey": "change-this-to-a-long-random-key"
```

In the Angular inbox page (`/inbox`) you are asked for this key once per
session; it is stored only in session storage. This is a simple gate, not
production authentication. For a public deployment, replace it with proper
login (for example ASP.NET Core Identity or JWT) before sharing the inbox URL.

## How to test the inbox end to end

1. Start the database, backend (`dotnet run`) and frontend (`ng serve`).
2. Open `http://localhost:4200`, scroll to Contact, fill the form as a test
   visitor and submit. You should see "Message received" only after the API
   returns 2xx.
3. Check your email (`msreeharsha4@gmail.com`) for the notification.
4. Open `http://localhost:4200/inbox`, enter your admin key. The test enquiry
   should be at the top, newest first, with its email notification status.
5. Try the filters (type and status), mark it Read, then Archived, then
   delete it. Delete the sample rows from the database before going live.

## Deploying

- Frontend: Vercel or Netlify. Build command `npm run build`, output
  `dist/portfolio-frontend/browser`. Set the production API URL in
  `src/environments/environment.prod.ts` to your deployed API URL.
- API + SQL: Azure is the natural home for .NET + SQL Server. App Service
  for the API, Azure SQL Database for `PortfolioDb`. Set the connection
  string, `AdminKey` and SMTP settings as App Service application settings
  (not in `appsettings.json`).
- Update CORS in `Program.cs` to your deployed frontend origin when you
  deploy (currently `http://localhost:4200`).

## Notes

- No em dashes are used in user-visible copy.
- Case studies use industry descriptions only; no client names.
