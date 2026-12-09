
export interface AuthResponse {
  customerId: number;
  fullName: string;
  email: string;
  role: string;
  token: string;
  expiresAt: string;
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  phoneNumber: string | null;
}

export interface LoginRequest {
  email: string;
  password: string;
}
