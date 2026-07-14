import { api } from './client';
import type { Attempt } from '../types';

export async function listAttempts(): Promise<Attempt[]> {
  const { data } = await api.get<Attempt[]>('/attempts');
  return data;
}

export async function createAttempt(targetEmail: string): Promise<Attempt> {
  const { data } = await api.post<Attempt>('/attempts', { targetEmail });
  return data;
}
