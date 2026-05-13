export type AppRole = "Requestor" | "Manager" | "FinanceAdmin" | "SystemAdmin";

export type RequestStatus =
  | "Draft"
  | "PendingManagerApproval"
  | "PendingFinanceReview"
  | "Approved"
  | "Rejected"
  | "Cancelled";

export interface UserProfile {
  id: string;
  fullName: string;
  email: string;
  department: string;
  role: AppRole;
}

export interface AuthResponse {
  token: string;
  expiresAtUtc: string;
  user: UserProfile;
}

export interface DashboardSummary {
  draftCount: number;
  pendingManagerApprovalCount: number;
  pendingFinanceReviewCount: number;
  approvedCount: number;
  rejectedCount: number;
  cancelledCount: number;
}

export interface SponsorshipType {
  id: number;
  name: string;
  description?: string;
  isActive: boolean;
}

export interface RequestSummary {
  id: string;
  requestTitle: string;
  requestorName: string;
  department: string;
  sponsorshipTypeName: string;
  requestedAmount: number;
  eventDate: string;
  status: RequestStatus;
  updatedAtUtc: string;
  availableActions: string[];
}

export interface WorkflowHistoryEntry {
  id: string;
  action: string;
  fromStatus: RequestStatus;
  toStatus: RequestStatus;
  actorName: string;
  actorRole: string;
  remarks?: string;
  occurredAtUtc: string;
}

export interface RequestDetails extends RequestSummary {
  requestorEmail: string;
  sponsorshipTypeId: number;
  eventOrOrganisationName: string;
  purposeJustification: string;
  supportingDocumentName?: string;
  supportingDocumentPath?: string;
  expectedBusinessBenefit?: string;
  requestorRemarks?: string;
  managerRemarks?: string;
  financeRemarks?: string;
  managerName: string;
  financeReviewerName?: string;
  createdAtUtc: string;
  submittedAtUtc?: string;
  approvedAtUtc?: string;
  cancelledAtUtc?: string;
  history: WorkflowHistoryEntry[];
}

export interface RequestFormState {
  requestTitle: string;
  requestorName: string;
  department: string;
  sponsorshipTypeId: number;
  eventOrOrganisationName: string;
  eventDate: string;
  requestedAmount: string;
  purposeJustification: string;
  expectedBusinessBenefit: string;
  requestorRemarks: string;
  supportingDocumentName: string;
  supportingDocumentPath: string;
}

export interface FileUploadResult {
  fileName: string;
  relativePath: string;
  publicUrl: string;
}
