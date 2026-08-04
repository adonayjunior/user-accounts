const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5247";

export interface UserDto {
  id: string;
  email: string;
  fullName: string;
  createdAtUtc: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: UserDto;
}

export interface RegisterRequest {
  email: string;
  password: string;
  fullName: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

interface ProblemDetails {
  title?: string;
  detail?: string;
}

export class ApiError extends Error {
  readonly status: number;

  constructor(message: string, status: number) {
    super(message);
    this.status = status;
  }
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let message = `Request failed with status ${response.status}`;
    try {
      const problem: ProblemDetails = await response.json();
      message = problem.detail ?? problem.title ?? message;
    } catch {
      // Body wasn't a ProblemDetails JSON payload — fall back to the generic message.
    }
    throw new ApiError(message, response.status);
  }
  return (await response.json()) as T;
}

export async function register(request: RegisterRequest): Promise<AuthResponse> {
  const response = await fetch(`${API_BASE_URL}/api/auth/register`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(request),
  });
  return handleResponse<AuthResponse>(response);
}

export async function login(request: LoginRequest): Promise<AuthResponse> {
  const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(request),
  });
  return handleResponse<AuthResponse>(response);
}

export async function fetchMe(accessToken: string): Promise<UserDto> {
  const response = await fetch(`${API_BASE_URL}/api/auth/me`, {
    headers: { Authorization: `Bearer ${accessToken}` },
  });
  return handleResponse<UserDto>(response);
}
