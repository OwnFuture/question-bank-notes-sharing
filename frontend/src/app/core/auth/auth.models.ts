
export type Role = 'Student' | 'Moderator' | 'Admin';

export interface UserInfo {
  id: string;
  name: string;
  email: string;
  rollNo: string;
  batch: string;
  role: Role;
}

export interface LoginRequest {
  identifier: string;
  password: string;
}

export interface RegisterRequest {
  name: string;
  email: string;
  rollNo: string;
  batch: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  user: UserInfo;
}
