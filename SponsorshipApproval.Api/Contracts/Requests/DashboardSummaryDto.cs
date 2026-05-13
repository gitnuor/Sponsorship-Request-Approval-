namespace SponsorshipApproval.Api.Contracts.Requests;

public class DashboardSummaryDto
{
    public int DraftCount { get; set; }
    public int PendingManagerApprovalCount { get; set; }
    public int PendingFinanceReviewCount { get; set; }
    public int ApprovedCount { get; set; }
    public int RejectedCount { get; set; }
    public int CancelledCount { get; set; }
}
