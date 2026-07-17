import { Injectable } from '@nestjs/common';
import { Observable, Subject } from 'rxjs';
import { AttemptResponse } from './attempt-response';

@Injectable()
export class AttemptsEventsService {
  private readonly attempts$ = new Subject<AttemptResponse>();

  publish(attempt: AttemptResponse): void {
    this.attempts$.next(attempt);
  }

  stream(): Observable<AttemptResponse> {
    return this.attempts$.asObservable();
  }
}
