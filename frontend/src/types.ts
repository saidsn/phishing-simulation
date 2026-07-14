export type AttemptStatus = 'created' | 'sent' | 'clicked' | 'failed';

export interface Attempt {
  id: string;
  targetEmail: string;
  status: AttemptStatus;
  clicked: boolean;
  sentAt?: string;
  clickedAt?: string;
  error?: string;
  createdAt: string;
}

export interface AuthUser {
  id: string;
  email: string;
}

export interface AuthResponse {
  accessToken: string;
  user: AuthUser;
}
