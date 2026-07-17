import { EventStreamContentType, fetchEventSource } from '@microsoft/fetch-event-source';
import { api, getToken } from './client';
import type { Attempt } from '../types';

export async function listAttempts(): Promise<Attempt[]> {
  const { data } = await api.get<Attempt[]>('/attempts');
  return data;
}

export async function createAttempt(targetEmail: string): Promise<Attempt> {
  const { data } = await api.post<Attempt>('/attempts', { targetEmail });
  return data;
}

interface AttemptStreamHandlers {
  onAttempt: (attempt: Attempt) => void;
  onOpen?: () => void;
}

export function subscribeToAttempts(handlers: AttemptStreamHandlers, signal: AbortSignal): void {
  fetchEventSource(`${api.defaults.baseURL}/attempts/stream`, {
    signal,
    openWhenHidden: true,
    headers: { Authorization: `Bearer ${getToken() ?? ''}` },
    async onopen(response) {
      if (response.ok && response.headers.get('content-type')?.includes(EventStreamContentType)) {
        handlers.onOpen?.();
        return;
      }
      throw new Error(`Attempts stream failed to open (${response.status})`);
    },
    onmessage(event) {
      if (!event.data) {
        return;
      }
      handlers.onAttempt(JSON.parse(event.data) as Attempt);
    },
  }).catch(() => undefined);
}
