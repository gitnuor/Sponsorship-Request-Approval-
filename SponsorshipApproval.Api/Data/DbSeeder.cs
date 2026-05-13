using Microsoft.EntityFrameworkCore;
using SponsorshipApproval.Api.Domain.Entities;
using SponsorshipApproval.Api.Domain.Enums;

namespace SponsorshipApproval.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext dbContext)
    {
        if (!await dbContext.SponsorshipTypes.AnyAsync())
        {
            dbContext.SponsorshipTypes.AddRange(
                new SponsorshipType { Name = "Event Sponsorship", Description = "Conference, fair, or summit sponsorship." },
                new SponsorshipType { Name = "Community Initiative", Description = "Community outreach and social impact programs." },
                new SponsorshipType { Name = "Brand Partnership", Description = "Partner-led awareness or co-marketing sponsorship." },
                new SponsorshipType { Name = "Educational Program", Description = "Training, scholarship, or academic collaboration support." });
        }

        if (!await dbContext.Users.AnyAsync())
        {
            var manager = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Michael Manager",
                Email = "manager@sponsorflow.local",
                Password = "Password123!",
                Department = "Operations",
                Role = AppRole.Manager
            };

            var finance = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Fiona Finance",
                Email = "finance@sponsorflow.local",
                Password = "Password123!",
                Department = "Finance",
                Role = AppRole.FinanceAdmin
            };

            var admin = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Sam System Admin",
                Email = "admin@sponsorflow.local",
                Password = "Password123!",
                Department = "IT",
                Role = AppRole.SystemAdmin
            };

            var requestor = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Alice Requestor",
                Email = "requestor@sponsorflow.local",
                Password = "Password123!",
                Department = "Marketing",
                Role = AppRole.Requestor,
                ManagerId = manager.Id
            };

            var secondRequestor = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Ben Requestor",
                Email = "requestor2@sponsorflow.local",
                Password = "Password123!",
                Department = "Sales",
                Role = AppRole.Requestor,
                ManagerId = manager.Id
            };

            dbContext.Users.AddRange(manager, finance, admin, requestor, secondRequestor);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.SponsorshipRequests.AnyAsync())
        {
            var users = await dbContext.Users.ToListAsync();
            var types = await dbContext.SponsorshipTypes.ToListAsync();

            var requestor = users.First(x => x.Email == "requestor@sponsorflow.local");
            var secondRequestor = users.First(x => x.Email == "requestor2@sponsorflow.local");
            var manager = users.First(x => x.Email == "manager@sponsorflow.local");
            var finance = users.First(x => x.Email == "finance@sponsorflow.local");

            var draftRequest = new SponsorshipRequest
            {
                Id = Guid.NewGuid(),
                RequestTitle = "Local Startup Expo Booth Support",
                RequestorName = requestor.FullName,
                Department = requestor.Department,
                RequestorId = requestor.Id,
                ManagerId = manager.Id,
                SponsorshipTypeId = types[0].Id,
                EventOrOrganisationName = "Dhaka Startup Expo",
                EventDate = DateTime.UtcNow.AddDays(30).Date,
                RequestedAmount = 4500,
                PurposeJustification = "Increase product visibility with startup founders and early adopters.",
                ExpectedBusinessBenefit = "Qualified leads and partnership pipeline growth.",
                Status = RequestStatus.Draft
            };

            var managerPendingRequest = new SponsorshipRequest
            {
                Id = Guid.NewGuid(),
                RequestTitle = "University Innovation Challenge",
                RequestorName = secondRequestor.FullName,
                Department = secondRequestor.Department,
                RequestorId = secondRequestor.Id,
                ManagerId = manager.Id,
                SponsorshipTypeId = types[3].Id,
                EventOrOrganisationName = "North South University Innovation Club",
                EventDate = DateTime.UtcNow.AddDays(45).Date,
                RequestedAmount = 8000,
                PurposeJustification = "Strengthen employer brand and recruit strong graduate talent.",
                ExpectedBusinessBenefit = "Access to student innovators and internship candidates.",
                Status = RequestStatus.PendingManagerApproval,
                SubmittedAtUtc = DateTime.UtcNow.AddDays(-2)
            };

            var financePendingRequest = new SponsorshipRequest
            {
                Id = Guid.NewGuid(),
                RequestTitle = "NGO Digital Inclusion Summit",
                RequestorName = requestor.FullName,
                Department = requestor.Department,
                RequestorId = requestor.Id,
                ManagerId = manager.Id,
                SponsorshipTypeId = types[1].Id,
                EventOrOrganisationName = "Digital Access Foundation",
                EventDate = DateTime.UtcNow.AddDays(60).Date,
                RequestedAmount = 12000,
                PurposeJustification = "Align CSR goals with digital inclusion messaging.",
                ExpectedBusinessBenefit = "Positive brand equity and media coverage.",
                Status = RequestStatus.PendingFinanceReview,
                SubmittedAtUtc = DateTime.UtcNow.AddDays(-5),
                ManagerRemarks = "Strong brand fit. Recommend finance review."
            };

            var approvedRequest = new SponsorshipRequest
            {
                Id = Guid.NewGuid(),
                RequestTitle = "Regional Tech Conference Platinum Sponsorship",
                RequestorName = secondRequestor.FullName,
                Department = secondRequestor.Department,
                RequestorId = secondRequestor.Id,
                ManagerId = manager.Id,
                SponsorshipTypeId = types[2].Id,
                EventOrOrganisationName = "TechNext Asia",
                EventDate = DateTime.UtcNow.AddDays(75).Date,
                RequestedAmount = 25000,
                PurposeJustification = "Position the company with CIO and CTO decision-makers.",
                ExpectedBusinessBenefit = "Enterprise lead generation and stronger partner ecosystem.",
                Status = RequestStatus.Approved,
                SubmittedAtUtc = DateTime.UtcNow.AddDays(-10),
                ApprovedAtUtc = DateTime.UtcNow.AddDays(-7),
                ManagerRemarks = "Approved based on pipeline impact.",
                FinanceRemarks = "Budget confirmed and approved.",
                ReviewedByFinanceAdminId = finance.Id
            };

            dbContext.SponsorshipRequests.AddRange(draftRequest, managerPendingRequest, financePendingRequest, approvedRequest);

            dbContext.WorkflowHistories.AddRange(
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = draftRequest.Id,
                    ActorId = requestor.Id,
                    Action = WorkflowActionType.Created,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.Draft,
                    Remarks = "Initial draft created."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = managerPendingRequest.Id,
                    ActorId = secondRequestor.Id,
                    Action = WorkflowActionType.Created,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.Draft,
                    Remarks = "Request drafted."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = managerPendingRequest.Id,
                    ActorId = secondRequestor.Id,
                    Action = WorkflowActionType.Submitted,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.PendingManagerApproval,
                    Remarks = "Submitted for manager review."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = financePendingRequest.Id,
                    ActorId = requestor.Id,
                    Action = WorkflowActionType.Created,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.Draft,
                    Remarks = "Request drafted."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = financePendingRequest.Id,
                    ActorId = requestor.Id,
                    Action = WorkflowActionType.Submitted,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.PendingManagerApproval,
                    Remarks = "Submitted for manager review."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = financePendingRequest.Id,
                    ActorId = manager.Id,
                    Action = WorkflowActionType.ManagerApproved,
                    FromStatus = RequestStatus.PendingManagerApproval,
                    ToStatus = RequestStatus.PendingFinanceReview,
                    Remarks = "Strong brand fit. Recommend finance review."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = approvedRequest.Id,
                    ActorId = secondRequestor.Id,
                    Action = WorkflowActionType.Created,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.Draft,
                    Remarks = "Request drafted."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = approvedRequest.Id,
                    ActorId = secondRequestor.Id,
                    Action = WorkflowActionType.Submitted,
                    FromStatus = RequestStatus.Draft,
                    ToStatus = RequestStatus.PendingManagerApproval,
                    Remarks = "Submitted for manager review."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = approvedRequest.Id,
                    ActorId = manager.Id,
                    Action = WorkflowActionType.ManagerApproved,
                    FromStatus = RequestStatus.PendingManagerApproval,
                    ToStatus = RequestStatus.PendingFinanceReview,
                    Remarks = "Approved based on pipeline impact."
                },
                new WorkflowHistory
                {
                    Id = Guid.NewGuid(),
                    SponsorshipRequestId = approvedRequest.Id,
                    ActorId = finance.Id,
                    Action = WorkflowActionType.FinanceApproved,
                    FromStatus = RequestStatus.PendingFinanceReview,
                    ToStatus = RequestStatus.Approved,
                    Remarks = "Budget confirmed and approved."
                });

            await dbContext.SaveChangesAsync();
        }
    }
}
