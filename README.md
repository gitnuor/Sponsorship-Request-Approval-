# Sponsorship Request Approval Workflow

A full-stack assessment project for a sponsorship request module with role-based approvals, workflow history, and PostgreSQL-backed persistence.

## Tech Stack
- Backend: ASP.NET Core 8 Web API
- Frontend: React 18 + Vite + TypeScript
- Database: PostgreSQL
- Auth: JWT bearer tokens
- API Docs: Swagger UI

## Features Delivered
- Login for Requestor, Manager, Finance Admin, and System Admin
- Sponsorship request creation, draft save, submit, and cancel
- Manager approval and rejection with remarks
- Finance final approval and rejection with remarks
- Status tracking across `Draft`, `Pending Manager Approval`, `Pending Finance Review`, `Approved`, `Rejected`, and `Cancelled`
- Workflow audit trail for every major state transition
- System admin sponsorship type maintenance
- Optional supporting document upload
- Seeded demo accounts and sample requests for quick testing

## Solution Structure
```text
SponsorshipApproval.Api/   ASP.NET Core API, workflow logic, EF Core, JWT, Swagger
frontend/                  React application
docs/                      Architecture and deployment notes
docker-compose.yml         Local PostgreSQL container
```

## Local Run Guide

### 1. Start PostgreSQL
The included Docker setup uses port `5433` to avoid conflicts with existing local PostgreSQL services.

```bash
docker compose up -d postgres
```

### 2. Run the backend
```bash
dotnet restore SponsorshipApproval.sln
dotnet run --project SponsorshipApproval.Api
```

Backend URLs:
- API base URL: `http://localhost:5000/api`
- Swagger UI: `http://localhost:5000/swagger`

### 3. Run the frontend
```bash
cd frontend
npm install
npm run dev
```

Frontend URL:
- `http://localhost:5173`

If needed, copy `frontend/.env.example` to `.env` and adjust `VITE_API_BASE_URL`.

### One-command local startup
From the repo root:

```powershell
.\start-dev.ps1
```

If you already installed packages and want a faster start:

```powershell
.\start-dev.ps1 -SkipInstall
```

To stop Docker PostgreSQL later:

```powershell
.\stop-dev.ps1
```

Then close the backend/frontend PowerShell windows opened by the launcher.

## Demo Login Accounts
- Requestor: `requestor@sponsorflow.local` / `Password123!`
- Requestor 2: `requestor2@sponsorflow.local` / `Password123!`
- Manager: `manager@sponsorflow.local` / `Password123!`
- Finance Admin: `finance@sponsorflow.local` / `Password123!`
- System Admin: `admin@sponsorflow.local` / `Password123!`

## Workflow Summary
1. Requestor creates a sponsorship request and saves it as draft.
2. Requestor submits the request, which moves it to `PendingManagerApproval`.
3. Manager approves or rejects the request with remarks.
4. Approved manager requests move to `PendingFinanceReview`.
5. Finance Admin performs the final approval or rejection.
6. Each action is stored in `WorkflowHistories`.

## API Highlights
- `POST /api/auth/login`
- `GET /api/dashboard/summary`
- `GET /api/sponsorshiprequests?scope=mine`
- `POST /api/sponsorshiprequests`
- `PUT /api/sponsorshiprequests/{id}`
- `POST /api/sponsorshiprequests/{id}/submit`
- `POST /api/sponsorshiprequests/{id}/cancel`
- `POST /api/sponsorshiprequests/{id}/manager-review`
- `POST /api/sponsorshiprequests/{id}/finance-review`
- `GET /api/sponsorshiptypes`
- `POST /api/files/upload`

## Architecture Notes
See:
- `docs/architecture.md`
- `docs/deployment-notes.md`

Short version:
- The backend uses controller-based APIs over EF Core entities with JWT auth and role policies.
- Workflow transitions are enforced server-side, not just hidden in the UI.
- The frontend is a role-aware React dashboard that surfaces only the actions the current user is allowed to perform.
- PostgreSQL stores master data, requests, users, and append-only workflow history.

## Assumptions and Tradeoffs
- Passwords are stored in plain text only for assessment speed; production should use hashing.
- `Database.EnsureCreated()` is used instead of migrations to reduce reviewer setup steps.
- Request cancellation is allowed while a request is still `Draft` or `Pending Manager Approval`.
- File uploads are stored on local disk under `wwwroot/uploads`.

## Verification Completed
- `dotnet build SponsorshipApproval.sln`
- `npm run build`
- API smoke test for login with seeded requestor account
- API smoke test for requestor request listing against PostgreSQL

## Deployment Fields
Live deployment was not performed inside this workspace, so these should be filled after hosting:

- Frontend testing URL: `TODO`
- Backend API URL: `TODO`
- Swagger / API documentation URL: `TODO`
- Test login accounts: use the seeded accounts above
- Git repository link: `TODO`
- Deployment notes: see `docs/deployment-notes.md`
