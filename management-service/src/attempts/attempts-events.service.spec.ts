import { AttemptsEventsService } from './attempts-events.service';

describe('AttemptsEventsService', () => {
  it('delivers published attempts to stream subscribers', (done) => {
    const service = new AttemptsEventsService();
    const attempt = { id: 'a1' } as any;

    service.stream().subscribe((value) => {
      expect(value).toBe(attempt);
      done();
    });

    service.publish(attempt);
  });
});
