# MPFT Clinic Space

A small internal web application for requesting clinical space and for administrators to accept or reject those requests. Built for the Band 6 Applications Developer practical exercise at Midlands Partnership University NHS Foundation Trust.

**Stack:** ASP.NET Core MVC (.NET 10 LTS) · Entity Framework Core 10 · SQL Server (LocalDB) · Bootstrap 5 · xUnit

![Database schema](docs/Screenshots/Screenshot%202026-11-28%20165945.png)

---

## Contents

1. [Running the application locally](#1-running-the-application-locally)
2. [Database, migrations and seed data](#2-database-migrations-and-seed-data)
3. [Test accounts](#3-test-accounts)
4. [Running the automated tests](#4-running-the-automated-tests)
5. [Email notifications](#5-email-notifications)
6. [Architecture](#6-architecture)
7. [Assumptions](#7-assumptions)
8. [Design decisions and trade-offs](#8-design-decisions-and-trade-offs)
9. [What I would do with more time](#9-what-i-would-do-with-more-time)
10. [Use of AI tools](#10-use-of-ai-tools)
11. [Screenshots](#11-screenshots)

---

## 1. Running the application locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (the repo's `global.json` pins the 10.0 SDK)
- SQL Server LocalDB, which is installed with Visual Studio's *ASP.NET and web development* workload (any SQL Server instance works if you change the connection string)
- Windows is assumed for LocalDB. On macOS/Linux, point the connection string at SQL Server in Docker.

### Steps

```powershell
git clone https://github.com/ShaviMith/mpft-clinic-space.git
cd mpft-clinic-space

dotnet tool restore                     # restores the pinned dotnet-ef 10.x tool
dotnet dev-certs https --trust          # once per machine, for https://localhost

dotnet run --project src/ClinicSpace.Web --launch-profile https
```

Open **https://localhost:7253**. You will be sent to the sign-in page.

On first start in the Development environment the app **creates the database, applies migrations and loads the seed data automatically**, so no separate database step is needed.

Connection string (`src/ClinicSpace.Web/appsettings.Development.json`):

```
Server=(localdb)\MSSQLLocalDB;Database=ClinicSpace;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

---

## 2. Database, migrations and seed data

The database is built **code-first** with EF Core migrations, which live in `src/ClinicSpace.Infrastructure/Data/Migrations`.

| Task | Command |
|---|---|
| Apply migrations manually | `dotnet ef database update -p src/ClinicSpace.Infrastructure -s src/ClinicSpace.Web` |
| Add a new migration | `dotnet ef migrations add <Name> -p src/ClinicSpace.Infrastructure -s src/ClinicSpace.Web -o Data/Migrations` |
| Drop and rebuild from scratch | `dotnet ef database drop -p src/ClinicSpace.Infrastructure -s src/ClinicSpace.Web`, then run the app again |
| SQL script for review/deployment | `dotnet ef migrations script --idempotent -p src/ClinicSpace.Infrastructure -s src/ClinicSpace.Web -o deploy.sql` |

**Seed data**

- *Roles* (Admin, Requester) and *request statuses* (Submitted, Accepted, Rejected) are lookup rows created by the migration itself (`HasData`).
- *Regions, sites, buildings and users* are loaded from the spreadsheet supplied with the exercise, saved as `buildings.csv` and `users.csv` in `src/ClinicSpace.Infrastructure/Data/Seeding` and embedded in the assembly. `DbSeeder` normalises the flat building list into Region → Site → Building (11 regions, 22 sites, 44 buildings), creates the 14 users and **hashes every password** before storing it.
- Seeding only runs in Development and only when the tables are empty, so restarting the app never creates duplicates.

---

## 3. Test accounts

All accounts come from the supplied data file (`users.csv`). Some examples:

| Role | Email | Password |
|---|---|---|
| Administrator | pat.jones@example.nhs.uk | AdminPass!23 |
| Administrator | aman.singh@example.nhs.uk | AdminPass!23 |
| Requester | riley.green@example.nhs.uk | Password123! |
| Requester | alex.evans@example.nhs.uk | Password123! |

These are test credentials provided for the exercise. They appear in plain text only in the seed CSV; the database stores PBKDF2 hashes.

---

## 4. Running the automated tests

```powershell
dotnet test
```

There are 12 tests, all passing:

**Unit tests** (`tests/ClinicSpace.Tests/Unit`) run `RequestService` against an in-memory SQLite database with a fixed clock and a substitute email sender. They cover:
- a new request is saved as Submitted with an audit row, and its input is tidied (trimmed, cost code upper-cased, email lower-cased)
- a start time in the past is rejected
- a building that doesn't belong to the chosen site is rejected
- a requester can't read another requester's request
- accepting updates the status, records who decided and when, adds an audit row and emails the requester
- rejecting without a reason is refused and no email is sent
- a request that's already decided can't be decided again
- an email failure doesn't undo a saved decision

**Integration tests** (`tests/ClinicSpace.Tests/Integration`) start the whole web app in memory with `WebApplicationFactory`. They check that:
- anonymous users are redirected to sign-in
- requesters are blocked from the admin pages
- a requester gets 404 for someone else's request
- the location API returns data

---

## 5. Email notifications

When an administrator accepts or rejects a request, the requester gets an email with the outcome, location, dates, the administrator's notes and a link to the request.

Email is configured in `src/ClinicSpace.Web/appsettings.json`:

```json
"Email": {
  "Mode": "Pickup",
  "PickupDirectory": "emails",
  "FromAddress": "clinicspace-noreply@example.nhs.uk",
  "SmtpHost": "localhost",
  "SmtpPort": 25,
  "AppBaseUrl": "https://localhost:7253"
}
```

**How to check it (default, Pickup mode):** accept or reject a request, then open `src/ClinicSpace.Web/emails`. Each notification is saved there as a standard `.eml` file, which you can open in Outlook or Windows Mail, or read in Notepad. Each send is also written to the application log. The folder is in `.gitignore`.

**Real SMTP (optional):** the same sender can deliver to a real server. To try it with a local test inbox:

```powershell
dotnet tool install -g Rnwood.Smtp4dev
smtp4dev
```

Set `"Mode": "Smtp"` (port 25 by default), restart the app, and the emails appear in the smtp4dev web inbox (http://localhost:5000). No code change is needed.

---

## 6. Architecture

```
src/
  ClinicSpace.Core            Entities, enums, interfaces, commands and business exceptions.
                              No references to EF Core, ASP.NET or email.
  ClinicSpace.Infrastructure  EF Core DbContext, configurations, migrations, seeding,
                              service implementations (requests, locations, auth) and email.
  ClinicSpace.Web             MVC controllers, view models, Razor views, the location JSON API,
                              cookie authentication and dependency injection wiring.
tests/
  ClinicSpace.Tests           Unit and integration tests.
```

Project references only point inwards: Web → Infrastructure → Core. Controllers depend on interfaces such as `IRequestService` and `IEmailSender`, and `Program.cs` decides which implementation is used, which is also how the tests swap in fakes.

**How a request flows:** controller (validates the form) → `RequestService` (applies the business rules) → EF Core → SQL Server. When a decision is made, the email is sent after the save succeeds.

**Data model:** Regions, Sites and Buildings are normalised from the flat spreadsheet. A request stores only `BuildingId`, so its site and region come from the building and can never disagree with it. Statuses and roles are lookup tables that match C# enums. `RequestStatusHistory` records every status change: who made it, when, and from which status to which.

---

## 7. Assumptions

- **Times** are entered and displayed in UK time and stored in UTC. Times that don't exist when the clocks go forward are rejected.
- A request must **start in the future** and **end after it starts**. There's no maximum length.
- Bookings are for a **building**, not a specific room, so there's no clash detection. Two requests for the same building at the same time are allowed and left for the administrator to judge.
- A **reason is mandatory when rejecting**, so the requester understands why. Notes are optional when accepting.
- Once accepted or rejected, a request is **final**. There's no edit or cancel in this version.
- **Requesters** see only their own requests. **Administrators** process requests but don't create them.
- **Cost code:** letters, numbers and hyphens, up to 20 characters, stored in upper case.
- The **notification goes to the requester** only. The budget holder isn't emailed.
- **Users come from the seed data.** There's no registration screen, because in production users and roles would come from Microsoft Entra ID.

---

## 8. Design decisions and trade-offs

- **.NET 10 LTS.** .NET 8 went out of support in November 2026 and .NET 11 is a standard-term release, so I chose the current long-term support version, which is what I'd expect an NHS team to standardise on. Package and tool versions are pinned so builds are repeatable.
- **Cookie authentication with `PasswordHasher<T>` rather than full ASP.NET Identity.** The brief asked for lightweight username/password sign-in. Identity would add a dozen tables and pages that aren't needed. Passwords are hashed with PBKDF2 and a per-user salt, and hashes are upgraded automatically if the algorithm is strengthened. Moving to **Entra ID** would mean swapping `AddCookie` for OpenID Connect; the role checks and `[Authorize]` attributes would stay the same.
- **Secure by default.** A global fallback policy requires sign-in on every page unless it's explicitly marked `[AllowAnonymous]`. Every POST checks an anti-forgery token. The return URL after sign-in must be local. The same message is shown for a wrong email or a wrong password. The auth cookie is HttpOnly, SameSite=Strict, and HTTPS-only outside development.
- **Validation in three layers.** View model attributes give fast, friendly messages. `RequestService` enforces the business rules whatever calls it, including checking on the server that the building really belongs to the chosen site. The database has a check constraint (end after start), unique indexes and foreign keys.
- **View models for forms, never entities.** This prevents over-posting: a user can't set `StatusId` by adding a form field. Read-only pages use entities loaded with `AsNoTracking()` to keep the code small. With more time I'd map those to display models as well.
- **No repository layer.** `RequestService` uses the `DbContext` directly, because EF Core already provides the repository and unit-of-work patterns. At this size another layer would add code without adding value.
- **Two protections against double decisions.** The service only allows Submitted → Accepted or Rejected, and a `rowversion` column gives optimistic concurrency, so if two administrators decide at the same moment the second gets an "already processed" message instead of silently overwriting the first.
- **The audit trail can't be deleted.** `RequestStatusHistory` uses `Restrict` rather than `Cascade`, so deleting a request can never remove its history. If deletion were ever needed, I'd use a soft delete.
- **Email after save.** The decision is committed first and the notification is sent afterwards. If sending fails, the error is logged and the decision stands, because the database is the record of truth.
- **The request reference** (`CS-000123`) is calculated from the identity key rather than stored, so it can't get out of sync. The primary key stays a plain `int`.
- **Migrations in development.** The app applies migrations at startup in Development only, for convenience. In a shared or live environment I'd deploy a reviewed, idempotent SQL script instead.
- **Tests use SQLite in memory.** It's fast and needs no setup, but SQL Server-specific features such as `rowversion` behave differently, so the test context turns that column into a normal one.

---

## 9. What I would do with more time

- Microsoft Entra ID single sign-on with roles from Entra groups
- An outbox table and background sender so failed emails are retried
- Cancelling requests (as a soft delete), and room-level booking with clash detection
- Search, paging and more filters on the admin list, plus an audit history view for administrators
- The NHS.UK frontend design system, and an automated accessibility check (for example axe) in the test run
- Integration tests against real SQL Server using Testcontainers
- A CI pipeline (GitHub Actions) to build and test every pull request
- Structured logging to Application Insights, and health checks

---

## 10. Use of AI tools

I used an AI assistant during this exercise.

I sketched the design on paper first: the tables and relationships, the request and approval flow, and the screens. This kind of request, approval and audit-history design is close to work I've done before on healthcare and finance systems. I then used AI to check my design against common approaches for similar applications. In my current role I mostly use EF Core for data access against an existing database, so I also used it to review the code-first side of this project, the entity configurations and migrations, to make sure they followed current good practice.

After that, I used it to draft code for each part of the application, which I went through, ran and tested myself. I didn't accept the output without checking it. A few examples of decisions I made and problems I found:

- The first draft set the audit history to delete in cascade with the request. I changed it to `Restrict`, because deleting a request shouldn't be able to remove its audit trail.
- I chose .NET 10 after finding that .NET 8 had just gone out of support, and pinned the SDK, tools and packages to version 10.
- During manual testing, rejecting a request saved it as Accepted. I checked the saved status and the audit history in SSMS to confirm what was actually stored, then followed up a model-binding warning (MVC1004, where a parameter and a property had the same name) and used the browser developer tools to inspect the submitted form, which also showed a stray space in a field name. I fixed both and retested.
- I found that `Terms.cshtml` had been removed along with unused template pages and restored it.

Everything in the repository is code I understand and can explain, and I verified the behaviour through the automated tests, manual testing of each user journey, and checking the data directly in SQL Server.

---

## 11. Screenshots

| | |
|---|---|
| Sign-in page | ![](docs/Screenshots/Logging%20page.png) |
| Sign-in validation (empty fields) | ![](docs/Screenshots/Error_Message_EMpty%20details_attempt.png) |
| Incorrect email or password | ![](docs/Screenshots/Incorrect%20detils.png) |
| Requester's first view, before any requests | ![](docs/Screenshots/After%201st%20logging%20before%20request.png) |
| New request form | ![](docs/Screenshots/New%20Request.png) |
| Dependent Region → Site → Building dropdowns | ![](docs/Screenshots/Load%20Bulding%20according%20to%20the%20Region%20%26%20Site.png) |
| Form validation | ![](docs/Screenshots/Validation.png) |
| Start date must be in the future | ![](docs/Screenshots/Start%20Time%20Validation.png) |
| Terms and conditions must be accepted | ![](docs/Screenshots/Terms%20and%20Condition%20validation.png) |
| Placeholder terms and conditions page | ![](docs/Screenshots/Terms%20and%20condition%20page.png) |
| Request submitted | ![](docs/Screenshots/Sucuessfull%20submitted%20request.png) |
| My requests | ![](docs/Screenshots/Requester%20can%20view%20their%20all%20request.png) |
| My requests showing Submitted, Accepted and Rejected | ![](docs/Screenshots/Requester%20Dashbord.png) |
| Location API returning JSON | ![](docs/Screenshots/RegionAPI.png) |
| Administrator review page: a reason is required to reject | ![](docs/Screenshots/Validation%20trigger%20Reject%20without%20reason.png) |
| Administrator list with filter, after accepting a request | ![](docs/Screenshots/Notification%20after%20accept%20request.png) |
| Administrator list after rejecting a request | ![](docs/Screenshots/Reject%20notification%20.png) |
| Email notification: accepted (.eml) | ![](docs/Screenshots/Accepted%20email.png) |
| Email notification: rejected (.eml) | ![](docs/Screenshots/Reject%20email.png) |
| Friendly page for a missing or someone else's request | ![](docs/Screenshots/Page%20not%20found.png) |
| Data in SQL Server: hashed passwords, a request and its audit row | ![](docs/Screenshots/Database%20Submit%20request.png) |
| Automated tests: 12 passed | ![](docs/Screenshots/Test%20run%20results.png) |
