import { AttemptStatus } from './schemas/attempt.schema';

export interface AttemptResponse {
  id: string;
  targetEmail: string;
  status: AttemptStatus;
  clicked: boolean;
  sentAt?: Date;
  clickedAt?: Date;
  error?: string;
  createdAt: Date;
}
