import type {
  AuthResponse,
  DashboardSummary,
  FileUploadResult,
  RequestDetails,
  RequestSummary,
  SponsorshipType
} from "./types";

const API_BASE = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5000/api";

type JsonBody = Record<string, unknown>;

async function request<T>(path: string, options: RequestInit = {}, token?: string): Promise<T> {
  const headers = new Headers(options.headers);

  if (!(options.body instanceof FormData)) {
    headers.set("Content-Type", "application/json");
  }

  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${API_BASE}${path}`, { ...options, headers });
  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    throw new Error(data?.message ?? "Request failed.");
  }

  return data as T;
}

export function login(email: string, password: string) {
  return request<AuthResponse>("/auth/login", {
    method: "POST",
    body: JSON.stringify({ email, password })
  });
}

export function getDashboard(token: string) {
  return request<DashboardSummary>("/dashboard/summary", {}, token);
}

export function getSponsorshipTypes(token: string, includeInactive = false) {
  return request<SponsorshipType[]>(`/sponsorshiptypes?includeInactive=${includeInactive}`, {}, token);
}

export function getRequests(token: string, scope: string) {
  return request<RequestSummary[]>(`/sponsorshiprequests?scope=${scope}`, {}, token);
}

export function getRequest(token: string, id: string) {
  return request<RequestDetails>(`/sponsorshiprequests/${id}`, {}, token);
}

export function createRequest(token: string, payload: JsonBody) {
  return request<RequestDetails>("/sponsorshiprequests", {
    method: "POST",
    body: JSON.stringify(payload)
  }, token);
}

export function updateRequest(token: string, id: string, payload: JsonBody) {
  return request<RequestDetails>(`/sponsorshiprequests/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload)
  }, token);
}

export function submitRequest(token: string, id: string, remarks?: string) {
  return request<RequestDetails>(`/sponsorshiprequests/${id}/submit`, {
    method: "POST",
    body: JSON.stringify({ remarks })
  }, token);
}

export function cancelRequest(token: string, id: string, remarks?: string) {
  return request<RequestDetails>(`/sponsorshiprequests/${id}/cancel`, {
    method: "POST",
    body: JSON.stringify({ remarks })
  }, token);
}

export function managerReview(token: string, id: string, approved: boolean, remarks?: string) {
  return request<RequestDetails>(`/sponsorshiprequests/${id}/manager-review`, {
    method: "POST",
    body: JSON.stringify({ approved, remarks })
  }, token);
}

export function financeReview(token: string, id: string, approved: boolean, remarks?: string) {
  return request<RequestDetails>(`/sponsorshiprequests/${id}/finance-review`, {
    method: "POST",
    body: JSON.stringify({ approved, remarks })
  }, token);
}

export function uploadFile(token: string, file: File) {
  const formData = new FormData();
  formData.append("file", file);
  return request<FileUploadResult>("/files/upload", {
    method: "POST",
    body: formData
  }, token);
}

export function createSponsorshipType(token: string, payload: JsonBody) {
  return request<SponsorshipType>("/sponsorshiptypes", {
    method: "POST",
    body: JSON.stringify(payload)
  }, token);
}

export function updateSponsorshipType(token: string, id: number, payload: JsonBody) {
  return request<SponsorshipType>(`/sponsorshiptypes/${id}`, {
    method: "PUT",
    body: JSON.stringify(payload)
  }, token);
}
