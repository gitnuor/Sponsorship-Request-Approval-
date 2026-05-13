# Architecture Overview

## Backend
- ASP.NET Core 8 Web API with controller-based endpoints.
- EF Core with PostgreSQL via `Npgsql`.
- JWT bearer authentication with role claims for Requestor, Manager, Finance Admin, and System Admin.
- Startup seeding creates demo users, sponsorship types, and sample requests so reviewers can test the workflow immediately.

## Frontend
- React 18 + Vite + TypeScript.
- Single-page dashboard with role-aware views instead of separate route-heavy modules to keep the demo focused and easy to review.
- Token is stored in `localStorage` for the assessment demo.

## Workflow Logic
- Draft -> Pending Manager Approval -> Pending Finance Review -> Approved.
- Manager and Finance Admin can reject at their stage, which moves the request to `Rejected`.
- Requestor can cancel while the request is still `Draft` or `Pending Manager Approval`.
- Every state change writes a `WorkflowHistory` entry for traceability.

## RBAC Rules
- Requestor: create drafts, edit drafts, submit, cancel eligible requests, and view own requests.
- Manager: view direct-report requests and approve/reject only `PendingManagerApproval` items assigned to them.
- Finance Admin: review only `PendingFinanceReview` requests and see submitted workflow items.
- System Admin: view all requests and maintain sponsorship types.

## Database Design
- `Users`: login identity, role, department, and manager relationship.
- `SponsorshipTypes`: master data for request categories.
- `SponsorshipRequests`: business record plus denormalized workflow remarks and timestamps.
- `WorkflowHistories`: append-only audit trail for status transitions and comments.

## Assumptions and Tradeoffs
- Passwords are stored as plain text only for demo speed; production should hash and salt them.
- `EnsureCreated()` is used instead of migrations to reduce setup friction for reviewers.
- File upload is stored on local disk under `wwwroot/uploads`; production would likely use object storage.
- System Admin settings are limited to sponsorship type maintenance, which satisfies the basic settings requirement without overbuilding the demo.
