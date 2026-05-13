using Microsoft.EntityFrameworkCore;
using SponsorshipApproval.Api.Domain.Entities;

namespace SponsorshipApproval.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<SponsorshipType> SponsorshipTypes => Set<SponsorshipType>();
    public DbSet<SponsorshipRequest> SponsorshipRequests => Set<SponsorshipRequest>();
    public DbSet<WorkflowHistory> WorkflowHistories => Set<WorkflowHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.FullName).HasMaxLength(150);
            entity.Property(x => x.Email).HasMaxLength(200);
            entity.Property(x => x.Password).HasMaxLength(100);
            entity.Property(x => x.Department).HasMaxLength(100);
            entity.Property(x => x.Role).HasConversion<string>();
            entity.HasOne(x => x.Manager)
                .WithMany(x => x.DirectReports)
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SponsorshipType>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.Property(x => x.Description).HasMaxLength(300);
        });

        modelBuilder.Entity<SponsorshipRequest>(entity =>
        {
            entity.Property(x => x.RequestTitle).HasMaxLength(200);
            entity.Property(x => x.RequestorName).HasMaxLength(150);
            entity.Property(x => x.Department).HasMaxLength(100);
            entity.Property(x => x.EventOrOrganisationName).HasMaxLength(200);
            entity.Property(x => x.RequestedAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasConversion<string>();
            entity.HasOne(x => x.Requestor)
                .WithMany(x => x.SubmittedRequests)
                .HasForeignKey(x => x.RequestorId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Manager)
                .WithMany()
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ReviewedByFinanceAdmin)
                .WithMany()
                .HasForeignKey(x => x.ReviewedByFinanceAdminId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WorkflowHistory>(entity =>
        {
            entity.Property(x => x.Action).HasConversion<string>();
            entity.Property(x => x.FromStatus).HasConversion<string>();
            entity.Property(x => x.ToStatus).HasConversion<string>();
            entity.HasOne(x => x.SponsorshipRequest)
                .WithMany(x => x.WorkflowHistory)
                .HasForeignKey(x => x.SponsorshipRequestId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Actor)
                .WithMany()
                .HasForeignKey(x => x.ActorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
