import { of } from 'rxjs';
import { SimulationClient } from './simulation.client';

describe('SimulationClient', () => {
  it('posts to the .NET send endpoint and returns the response data', async () => {
    const http = {
      post: jest.fn().mockReturnValue(of({ data: { trackingUrl: 'http://sim/api/track/t1', sentAt: '2026-01-01' } })),
    };
    const config = { get: jest.fn().mockReturnValue('http://sim:5080/') };

    const client = new SimulationClient(http as any, config as any);
    const result = await client.sendPhishingEmail('t1', 'victim@example.com');

    expect(http.post).toHaveBeenCalledWith(
      'http://sim:5080/api/simulation/send',
      { trackingId: 't1', targetEmail: 'victim@example.com' },
      expect.objectContaining({ timeout: expect.any(Number) }),
    );
    expect(result).toEqual({ trackingUrl: 'http://sim/api/track/t1', sentAt: '2026-01-01' });
  });
});
