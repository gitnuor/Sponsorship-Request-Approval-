import { useEffect, useMemo, useState, type FormEvent } from "react";
import {
  cancelRequest,
  createRequest,
  createSponsorshipType,
  financeReview,
  getDashboard,
  getRequest,
  getRequests,
  getSponsorshipTypes,
  login,
  managerReview,
  submitRequest,
  updateRequest,
  updateSponsorshipType,
  uploadFile
} from "./api";
import type {
  AppRole,
  AuthResponse,
  DashboardSummary,
  RequestDetails,
  RequestFormState,
  RequestSummary,
  SponsorshipType,
  UserProfile
} from "./types";

type Session = AuthResponse;
type ViewKey = "requests" | "form" | "types";

const sessionKey = "sponsorflow_session";

function defaultForm(user?: UserProfile): RequestFormState {
  return {
    requestTitle: "",
    requestorName: user?.fullName ?? "",
    department: user?.department ?? "",
    sponsorshipTypeId: 0,
    eventOrOrganisationName: "",
    eventDate: "",
    requestedAmount: "",
    purposeJustification: "",
    expectedBusinessBenefit: "",
    requestorRemarks: "",
    supportingDocumentName: "",
    supportingDocumentPath: ""
  };
}

function App() {
  const [session, setSession] = useState<Session | null>(() => {
    const saved = localStorage.getItem(sessionKey);
    return saved ? (JSON.parse(saved) as Session) : null;
  });
  const [dashboard, setDashboard] = useState<DashboardSummary | null>(null);
  const [requests, setRequests] = useState<RequestSummary[]>([]);
  const [selectedRequest, setSelectedRequest] = useState<RequestDetails | null>(null);
  const [selectedRequestId, setSelectedRequestId] = useState<string>("");
  const [types, setTypes] = useState<SponsorshipType[]>([]);
  const [activeView, setActiveView] = useState<ViewKey>("requests");
  const [requestForm, setRequestForm] = useState<RequestFormState>(defaultForm());
  const [editingRequestId, setEditingRequestId] = useState<string>("");
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [decisionRemarks, setDecisionRemarks] = useState("");
  const [authForm, setAuthForm] = useState({ email: "requestor@sponsorflow.local", password: "Password123!" });
  const [typeForm, setTypeForm] = useState({ id: 0, name: "", description: "", isActive: true });
  const [scope, setScope] = useState("mine");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  const token = session?.token ?? "";
  const role = session?.user.role;

  const summaryCards = useMemo(() => {
    if (!dashboard) {
      return [];
    }

    return [
      { label: "Draft", value: dashboard.draftCount },
      { label: "Manager Queue", value: dashboard.pendingManagerApprovalCount },
      { label: "Finance Queue", value: dashboard.pendingFinanceReviewCount },
      { label: "Approved", value: dashboard.approvedCount },
      { label: "Rejected", value: dashboard.rejectedCount },
      { label: "Cancelled", value: dashboard.cancelledCount }
    ];
  }, [dashboard]);

  useEffect(() => {
    if (!session) {
      return;
    }

    localStorage.setItem(sessionKey, JSON.stringify(session));
    setRequestForm((current) => ({
      ...defaultForm(session.user),
      sponsorshipTypeId: current.sponsorshipTypeId
    }));
  }, [session]);

  useEffect(() => {
    if (!session) {
      return;
    }

    void refreshScreen();
  }, [session, scope]);

  useEffect(() => {
    if (!token || !selectedRequestId) {
      setSelectedRequest(null);
      return;
    }

    void getRequest(token, selectedRequestId)
      .then(setSelectedRequest)
      .catch((requestError: Error) => setError(requestError.message));
  }, [selectedRequestId, token]);

  async function refreshScreen() {
    if (!session) {
      return;
    }

    setLoading(true);
    setError("");

    try {
      const includeInactive = role === "SystemAdmin";
      const [dashboardData, requestData, typeData] = await Promise.all([
        getDashboard(token),
        getRequests(token, scope),
        getSponsorshipTypes(token, includeInactive)
      ]);

      setDashboard(dashboardData);
      setRequests(requestData);
      setTypes(typeData);
    } catch (refreshError) {
      setError((refreshError as Error).message);
    } finally {
      setLoading(false);
    }
  }

  async function handleLogin(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setNotice("");

    try {
      const nextSession = await login(authForm.email, authForm.password);
      setSession(nextSession);
      setScope(getDefaultScope(nextSession.user.role));
      setActiveView(nextSession.user.role === "SystemAdmin" ? "types" : "requests");
      setSelectedRequestId("");
      setEditingRequestId("");
      setDecisionRemarks("");
      setNotice(`Signed in as ${nextSession.user.fullName}.`);
    } catch (loginError) {
      setError((loginError as Error).message);
    }
  }

  function handleLogout() {
    localStorage.removeItem(sessionKey);
    setSession(null);
    setDashboard(null);
    setRequests([]);
    setSelectedRequest(null);
    setSelectedRequestId("");
    setRequestForm(defaultForm());
    setEditingRequestId("");
    setSelectedFile(null);
    setNotice("");
    setError("");
  }

  async function persistRequest(submitAfterSave: boolean) {
    if (!session) {
      return;
    }

    setLoading(true);
    setError("");
    setNotice("");

    try {
      const payload = await buildRequestPayload();
      const saved = editingRequestId
        ? await updateRequest(token, editingRequestId, payload)
        : await createRequest(token, payload);

      let current = saved;
      if (submitAfterSave) {
        current = await submitRequest(token, saved.id, requestForm.requestorRemarks);
      }

      setNotice(submitAfterSave ? "Request submitted for approval." : "Draft saved.");
      setSelectedRequestId(current.id);
      setEditingRequestId("");
      setSelectedFile(null);
      setRequestForm(defaultForm(session.user));
      setScope(getDefaultScope(session.user.role));
      setActiveView("requests");
      await refreshScreen();
    } catch (persistError) {
      setError((persistError as Error).message);
    } finally {
      setLoading(false);
    }
  }

  async function buildRequestPayload() {
    let supportingDocumentName = requestForm.supportingDocumentName;
    let supportingDocumentPath = requestForm.supportingDocumentPath;

    if (selectedFile) {
      const upload = await uploadFile(token, selectedFile);
      supportingDocumentName = upload.fileName;
      supportingDocumentPath = upload.publicUrl;
    }

    return {
      requestTitle: requestForm.requestTitle,
      requestorName: requestForm.requestorName,
      department: requestForm.department,
      sponsorshipTypeId: Number(requestForm.sponsorshipTypeId),
      eventOrOrganisationName: requestForm.eventOrOrganisationName,
      eventDate: requestForm.eventDate,
      requestedAmount: Number(requestForm.requestedAmount),
      purposeJustification: requestForm.purposeJustification,
      expectedBusinessBenefit: requestForm.expectedBusinessBenefit || null,
      requestorRemarks: requestForm.requestorRemarks || null,
      supportingDocumentName: supportingDocumentName || null,
      supportingDocumentPath: supportingDocumentPath || null
    };
  }

  function startDraft(request?: RequestDetails) {
    if (!session) {
      return;
    }

    if (!request) {
      setEditingRequestId("");
      setRequestForm(defaultForm(session.user));
      setSelectedFile(null);
      setActiveView("form");
      return;
    }

    setEditingRequestId(request.id);
    setRequestForm({
      requestTitle: request.requestTitle,
      requestorName: request.requestorName,
      department: request.department,
      sponsorshipTypeId: request.sponsorshipTypeId,
      eventOrOrganisationName: request.eventOrOrganisationName,
      eventDate: request.eventDate.slice(0, 10),
      requestedAmount: String(request.requestedAmount),
      purposeJustification: request.purposeJustification,
      expectedBusinessBenefit: request.expectedBusinessBenefit ?? "",
      requestorRemarks: request.requestorRemarks ?? "",
      supportingDocumentName: request.supportingDocumentName ?? "",
      supportingDocumentPath: request.supportingDocumentPath ?? ""
    });
    setSelectedFile(null);
    setActiveView("form");
  }

  async function handleCancelRequest() {
    if (!selectedRequest) {
      return;
    }

    setLoading(true);
    try {
      await cancelRequest(token, selectedRequest.id, decisionRemarks);
      setDecisionRemarks("");
      setNotice("Request cancelled.");
      await refreshScreen();
      setSelectedRequestId(selectedRequest.id);
    } catch (cancelError) {
      setError((cancelError as Error).message);
    } finally {
      setLoading(false);
    }
  }

  async function handleSubmitExistingDraft() {
    if (!selectedRequest) {
      return;
    }

    setLoading(true);
    try {
      await submitRequest(token, selectedRequest.id, decisionRemarks);
      setDecisionRemarks("");
      setNotice("Request submitted for approval.");
      await refreshScreen();
      setSelectedRequestId(selectedRequest.id);
    } catch (submitError) {
      setError((submitError as Error).message);
    } finally {
      setLoading(false);
    }
  }

  async function handleDecision(approved: boolean) {
    if (!selectedRequest || !role) {
      return;
    }

    setLoading(true);
    try {
      if (role === "Manager") {
        await managerReview(token, selectedRequest.id, approved, decisionRemarks);
      } else if (role === "FinanceAdmin") {
        await financeReview(token, selectedRequest.id, approved, decisionRemarks);
      }

      setDecisionRemarks("");
      setNotice(approved ? "Decision recorded as approved." : "Decision recorded as rejected.");
      await refreshScreen();
      setSelectedRequestId(selectedRequest.id);
    } catch (decisionError) {
      setError((decisionError as Error).message);
    } finally {
      setLoading(false);
    }
  }

  async function saveSponsorshipType(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    setLoading(true);
    try {
      if (typeForm.id) {
        await updateSponsorshipType(token, typeForm.id, typeForm);
        setNotice("Sponsorship type updated.");
      } else {
        await createSponsorshipType(token, typeForm);
        setNotice("Sponsorship type added.");
      }

      setTypeForm({ id: 0, name: "", description: "", isActive: true });
      await refreshScreen();
    } catch (typeError) {
      setError((typeError as Error).message);
    } finally {
      setLoading(false);
    }
  }

  if (!session) {
    return (
      <div className="auth-shell">
        <div className="auth-panel">
          <p className="eyebrow">Assessment Demo</p>
          <h1>SponsorFlow</h1>
          <p className="lead">
            A streamlined sponsorship request workflow with role-based approvals and a clean audit trail.
          </p>
          <form onSubmit={handleLogin} className="card form-grid">
            <label>
              Email
              <input
                value={authForm.email}
                onChange={(event) => setAuthForm((current) => ({ ...current, email: event.target.value }))}
              />
            </label>
            <label>
              Password
              <input
                type="password"
                value={authForm.password}
                onChange={(event) => setAuthForm((current) => ({ ...current, password: event.target.value }))}
              />
            </label>
            <button type="submit">Sign In</button>
          </form>
          <div className="demo-grid">
            <div className="card">
              <strong>Requestor</strong>
              <span>requestor@sponsorflow.local</span>
              <span>Password123!</span>
            </div>
            <div className="card">
              <strong>Manager</strong>
              <span>manager@sponsorflow.local</span>
              <span>Password123!</span>
            </div>
            <div className="card">
              <strong>Finance Admin</strong>
              <span>finance@sponsorflow.local</span>
              <span>Password123!</span>
            </div>
            <div className="card">
              <strong>System Admin</strong>
              <span>admin@sponsorflow.local</span>
              <span>Password123!</span>
            </div>
          </div>
          {error ? <p className="message error">{error}</p> : null}
        </div>
      </div>
    );
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <div>
          <p className="eyebrow">Sponsorship Approval Workflow</p>
          <h1>Welcome, {session.user.fullName}</h1>
          <p className="lead">
            {session.user.role} | {session.user.department}
          </p>
        </div>
        <div className="topbar-actions">
          {role === "Requestor" ? <button onClick={() => startDraft()}>New Request</button> : null}
          <button className="secondary" onClick={handleLogout}>Log Out</button>
        </div>
      </header>

      <section className="summary-grid">
        {summaryCards.map((card) => (
          <article className="summary-card" key={card.label}>
            <span>{card.label}</span>
            <strong>{card.value}</strong>
          </article>
        ))}
      </section>

      <nav className="toolbar">
        <button className={activeView === "requests" ? "active" : ""} onClick={() => setActiveView("requests")}>
          Requests
        </button>
        {role === "Requestor" ? (
          <button className={activeView === "form" ? "active" : ""} onClick={() => startDraft()}>
            Request Form
          </button>
        ) : null}
        {role === "SystemAdmin" ? (
          <button className={activeView === "types" ? "active" : ""} onClick={() => setActiveView("types")}>
            Sponsorship Types
          </button>
        ) : null}
      </nav>

      {notice ? <p className="message success">{notice}</p> : null}
      {error ? <p className="message error">{error}</p> : null}

      {activeView === "form" && role === "Requestor" ? (
        <section className="card form-card">
          <div className="section-title">
            <h2>{editingRequestId ? "Edit Draft" : "New Sponsorship Request"}</h2>
            <p>Save as draft first or submit directly to your manager.</p>
          </div>
          <div className="form-grid two-columns">
            <label>
              Request Title
              <input value={requestForm.requestTitle} onChange={(event) => updateForm("requestTitle", event.target.value)} />
            </label>
            <label>
              Requestor Name
              <input value={requestForm.requestorName} onChange={(event) => updateForm("requestorName", event.target.value)} />
            </label>
            <label>
              Department
              <input value={requestForm.department} onChange={(event) => updateForm("department", event.target.value)} />
            </label>
            <label>
              Sponsorship Type
              <select
                value={requestForm.sponsorshipTypeId}
                onChange={(event) => updateForm("sponsorshipTypeId", Number(event.target.value))}
              >
                <option value={0}>Select a type</option>
                {types.filter((type) => type.isActive).map((type) => (
                  <option key={type.id} value={type.id}>{type.name}</option>
                ))}
              </select>
            </label>
            <label>
              Event / Organisation Name
              <input
                value={requestForm.eventOrOrganisationName}
                onChange={(event) => updateForm("eventOrOrganisationName", event.target.value)}
              />
            </label>
            <label>
              Event Date
              <input type="date" value={requestForm.eventDate} onChange={(event) => updateForm("eventDate", event.target.value)} />
            </label>
            <label>
              Requested Amount
              <input
                type="number"
                min="1"
                step="0.01"
                value={requestForm.requestedAmount}
                onChange={(event) => updateForm("requestedAmount", event.target.value)}
              />
            </label>
            <label>
              Supporting Document
              <input
                type="file"
                onChange={(event) => setSelectedFile(event.target.files?.[0] ?? null)}
              />
            </label>
            <label className="wide">
              Purpose / Justification
              <textarea
                rows={4}
                value={requestForm.purposeJustification}
                onChange={(event) => updateForm("purposeJustification", event.target.value)}
              />
            </label>
            <label className="wide">
              Expected Business Benefit
              <textarea
                rows={3}
                value={requestForm.expectedBusinessBenefit}
                onChange={(event) => updateForm("expectedBusinessBenefit", event.target.value)}
              />
            </label>
            <label className="wide">
              Remarks
              <textarea
                rows={3}
                value={requestForm.requestorRemarks}
                onChange={(event) => updateForm("requestorRemarks", event.target.value)}
              />
            </label>
          </div>
          {requestForm.supportingDocumentName ? (
            <p className="helper-text">Current file: {requestForm.supportingDocumentName}</p>
          ) : null}
          <div className="button-row">
            <button onClick={() => void persistRequest(false)} disabled={loading}>Save Draft</button>
            <button onClick={() => void persistRequest(true)} disabled={loading}>Submit Request</button>
          </div>
        </section>
      ) : null}

      {activeView === "types" && role === "SystemAdmin" ? (
        <section className="grid-layout single">
          <article className="card">
            <div className="section-title">
              <h2>Manage Sponsorship Types</h2>
              <p>Basic master data for the request form.</p>
            </div>
            <form className="form-grid" onSubmit={saveSponsorshipType}>
              <label>
                Name
                <input value={typeForm.name} onChange={(event) => setTypeForm((current) => ({ ...current, name: event.target.value }))} />
              </label>
              <label>
                Description
                <input
                  value={typeForm.description}
                  onChange={(event) => setTypeForm((current) => ({ ...current, description: event.target.value }))}
                />
              </label>
              <label className="toggle">
                <input
                  type="checkbox"
                  checked={typeForm.isActive}
                  onChange={(event) => setTypeForm((current) => ({ ...current, isActive: event.target.checked }))}
                />
                Active
              </label>
              <button type="submit">{typeForm.id ? "Update Type" : "Add Type"}</button>
            </form>
          </article>
          <article className="card">
            <table>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Description</th>
                  <th>Status</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {types.map((type) => (
                  <tr key={type.id}>
                    <td>{type.name}</td>
                    <td>{type.description}</td>
                    <td>{type.isActive ? "Active" : "Inactive"}</td>
                    <td>
                      <button
                        className="ghost"
                        onClick={() => setTypeForm({
                          id: type.id,
                          name: type.name,
                          description: type.description ?? "",
                          isActive: type.isActive
                        })}
                      >
                        Edit
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </article>
        </section>
      ) : null}

      {activeView === "requests" ? (
        <section className="grid-layout">
          <article className="card">
            <div className="section-title">
              <h2>{getListTitle(role, scope)}</h2>
              <p>Choose a request to see details, history, and next actions.</p>
            </div>
            <div className="scope-row">
              {getScopes(role).map((scopeOption) => (
                <button
                  key={scopeOption.value}
                  className={scope === scopeOption.value ? "active" : ""}
                  onClick={() => {
                    setScope(scopeOption.value);
                    setSelectedRequestId("");
                  }}
                >
                  {scopeOption.label}
                </button>
              ))}
            </div>
            <table>
              <thead>
                <tr>
                  <th>Title</th>
                  <th>Requestor</th>
                  <th>Type</th>
                  <th>Amount</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {requests.map((request) => (
                  <tr
                    key={request.id}
                    className={selectedRequestId === request.id ? "selected-row" : ""}
                    onClick={() => setSelectedRequestId(request.id)}
                  >
                    <td>{request.requestTitle}</td>
                    <td>{request.requestorName}</td>
                    <td>{request.sponsorshipTypeName}</td>
                    <td>${request.requestedAmount.toLocaleString()}</td>
                    <td><span className={`status-pill ${request.status}`}>{formatStatus(request.status)}</span></td>
                  </tr>
                ))}
              </tbody>
            </table>
            {!requests.length ? <p className="helper-text">No requests found for this view.</p> : null}
          </article>

          <article className="card details-card">
            {selectedRequest ? (
              <>
                <div className="section-title">
                  <h2>{selectedRequest.requestTitle}</h2>
                  <p>{selectedRequest.requestorName} | {selectedRequest.department}</p>
                </div>
                <div className="detail-grid">
                  <div><strong>Status</strong><span>{formatStatus(selectedRequest.status)}</span></div>
                  <div><strong>Type</strong><span>{selectedRequest.sponsorshipTypeName}</span></div>
                  <div><strong>Manager</strong><span>{selectedRequest.managerName}</span></div>
                  <div><strong>Amount</strong><span>${selectedRequest.requestedAmount.toLocaleString()}</span></div>
                  <div><strong>Event</strong><span>{selectedRequest.eventOrOrganisationName}</span></div>
                  <div><strong>Event Date</strong><span>{formatDate(selectedRequest.eventDate)}</span></div>
                </div>
                <p><strong>Purpose:</strong> {selectedRequest.purposeJustification}</p>
                {selectedRequest.expectedBusinessBenefit ? <p><strong>Expected Benefit:</strong> {selectedRequest.expectedBusinessBenefit}</p> : null}
                {selectedRequest.requestorRemarks ? <p><strong>Requestor Remarks:</strong> {selectedRequest.requestorRemarks}</p> : null}
                {selectedRequest.managerRemarks ? <p><strong>Manager Remarks:</strong> {selectedRequest.managerRemarks}</p> : null}
                {selectedRequest.financeRemarks ? <p><strong>Finance Remarks:</strong> {selectedRequest.financeRemarks}</p> : null}
                {selectedRequest.supportingDocumentPath ? (
                  <p>
                    <strong>Supporting Document:</strong>{" "}
                    <a href={selectedRequest.supportingDocumentPath} target="_blank" rel="noreferrer">
                      {selectedRequest.supportingDocumentName ?? "Open document"}
                    </a>
                  </p>
                ) : null}

                {selectedRequest.availableActions.includes("edit") ? (
                  <div className="button-row">
                    <button onClick={() => startDraft(selectedRequest)}>Edit Draft</button>
                  </div>
                ) : null}

                {selectedRequest.availableActions.some((action) => ["cancel", "approve", "reject", "submit"].includes(action)) ? (
                  <div className="decision-panel">
                    <label>
                      Remarks
                      <textarea rows={3} value={decisionRemarks} onChange={(event) => setDecisionRemarks(event.target.value)} />
                    </label>
                    <div className="button-row">
                      {selectedRequest.availableActions.includes("submit") ? (
                        <button onClick={() => void handleSubmitExistingDraft()}>Submit for Approval</button>
                      ) : null}
                      {selectedRequest.availableActions.includes("cancel") ? (
                        <button className="secondary" onClick={() => void handleCancelRequest()}>Cancel Request</button>
                      ) : null}
                      {selectedRequest.availableActions.includes("approve") ? (
                        <button onClick={() => void handleDecision(true)}>Approve</button>
                      ) : null}
                      {selectedRequest.availableActions.includes("reject") ? (
                        <button className="secondary" onClick={() => void handleDecision(false)}>Reject</button>
                      ) : null}
                    </div>
                  </div>
                ) : null}

                <div className="history-block">
                  <h3>Workflow History</h3>
                  {selectedRequest.history.map((entry) => (
                    <div className="history-item" key={entry.id}>
                      <strong>{entry.action}</strong>
                      <span>{entry.actorName} ({entry.actorRole})</span>
                      <span>{formatDateTime(entry.occurredAtUtc)}</span>
                      <p>{entry.remarks || `${formatStatus(entry.fromStatus)} to ${formatStatus(entry.toStatus)}`}</p>
                    </div>
                  ))}
                </div>
              </>
            ) : (
              <div className="empty-state">
                <h2>Select a request</h2>
                <p>Details, actions, and workflow history will appear here.</p>
              </div>
            )}
          </article>
        </section>
      ) : null}

      {loading ? <p className="message info">Refreshing data...</p> : null}
    </div>
  );

  function updateForm<Key extends keyof RequestFormState>(key: Key, value: RequestFormState[Key]) {
    setRequestForm((current) => ({ ...current, [key]: value }));
  }
}

function getDefaultScope(role: AppRole) {
  if (role === "Manager") return "pending-manager";
  if (role === "FinanceAdmin") return "pending-finance";
  return "mine";
}

function getScopes(role?: AppRole) {
  switch (role) {
    case "Requestor":
      return [{ label: "My Requests", value: "mine" }];
    case "Manager":
      return [
        { label: "Pending Approval", value: "pending-manager" },
        { label: "All Managed", value: "all" }
      ];
    case "FinanceAdmin":
      return [
        { label: "Pending Review", value: "pending-finance" },
        { label: "All Submitted", value: "all" }
      ];
    case "SystemAdmin":
      return [{ label: "All Requests", value: "all" }];
    default:
      return [];
  }
}

function getListTitle(role: AppRole | undefined, scope: string) {
  if (role === "Manager" && scope === "pending-manager") return "Manager Approval Queue";
  if (role === "FinanceAdmin" && scope === "pending-finance") return "Finance Review Queue";
  if (role === "SystemAdmin") return "All Sponsorship Requests";
  return "Request Tracker";
}

function formatStatus(status: string) {
  return status
    .replace(/([a-z])([A-Z])/g, "$1 $2")
    .replace("Pending ", "Pending ");
}

function formatDate(value?: string) {
  if (!value) return "-";
  return new Date(value).toLocaleDateString();
}

function formatDateTime(value?: string) {
  if (!value) return "-";
  return new Date(value).toLocaleString();
}

export default App;
