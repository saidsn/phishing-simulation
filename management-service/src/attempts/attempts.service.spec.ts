import { NotFoundException } from '@nestjs/common';
import { AttemptsService } from './attempts.service';
import { AttemptStatus } from './schemas/attempt.schema';

function makeAttemptDoc(overrides: Record<string, unknown> = {}) {
  return {
    id: 'a1',
    targetEmail: 'victim@example.com',
    trackingId: 'track-1',
    status: AttemptStatus.Created,
    createdAt: new Date('2026-01-01T00:00:00Z'),
    save: jest.fn().mockResolvedValue(undefined),
    ...overrides,
  } as any;
}

describe('AttemptsService', () => {
  let model: { create: jest.Mock; find: jest.Mock; findOne: jest.Mock };
  let simulationClient: { sendPhishingEmail: jest.Mock };
  let events: { publish: jest.Mock };
  let service: AttemptsService;

  beforeEach(() => {
    model = { create: jest.fn(), find: jest.fn(), findOne: jest.fn() };
    simulationClient = { sendPhishingEmail: jest.fn() };
    events = { publish: jest.fn() };
    service = new AttemptsService(model as any, simulationClient as any, events as any);
  });

  describe('create', () => {
    it('records the attempt, sends the email, marks it sent, and publishes', async () => {
      const doc = makeAttemptDoc();
      model.create.mockResolvedValue(doc);
      simulationClient.sendPhishingEmail.mockResolvedValue({ trackingUrl: 'u', sentAt: 's' });

      const result = await service.create('admin1', 'victim@example.com');

      expect(simulationClient.sendPhishingEmail).toHaveBeenCalledWith('track-1', 'victim@example.com');
      expect(doc.status).toBe(AttemptStatus.Sent);
      expect(doc.sentAt).toBeInstanceOf(Date);
      expect(doc.save).toHaveBeenCalled();
      expect(events.publish).toHaveBeenCalledTimes(1);
      expect(result.status).toBe(AttemptStatus.Sent);
    });

    it('marks the attempt failed and records the error when sending throws', async () => {
      const doc = makeAttemptDoc();
      model.create.mockResolvedValue(doc);
      simulationClient.sendPhishingEmail.mockRejectedValue(new Error('smtp down'));

      const result = await service.create('admin1', 'victim@example.com');

      expect(doc.status).toBe(AttemptStatus.Failed);
      expect(doc.error).toBe('smtp down');
      expect(doc.save).toHaveBeenCalled();
      expect(result.status).toBe(AttemptStatus.Failed);
    });
  });

  describe('markClicked', () => {
    it('marks a sent attempt clicked and publishes the change', async () => {
      const doc = makeAttemptDoc({ status: AttemptStatus.Sent });
      model.findOne.mockReturnValue({ exec: jest.fn().mockResolvedValue(doc) });

      await service.markClicked('track-1');

      expect(doc.status).toBe(AttemptStatus.Clicked);
      expect(doc.clickedAt).toBeInstanceOf(Date);
      expect(doc.save).toHaveBeenCalled();
      expect(events.publish).toHaveBeenCalledTimes(1);
    });

    it('is idempotent: a second click does not re-save or re-publish', async () => {
      const doc = makeAttemptDoc({ status: AttemptStatus.Clicked });
      model.findOne.mockReturnValue({ exec: jest.fn().mockResolvedValue(doc) });

      await service.markClicked('track-1');

      expect(doc.save).not.toHaveBeenCalled();
      expect(events.publish).not.toHaveBeenCalled();
    });

    it('throws NotFound for an unknown tracking id', async () => {
      model.findOne.mockReturnValue({ exec: jest.fn().mockResolvedValue(null) });

      await expect(service.markClicked('unknown')).rejects.toBeInstanceOf(NotFoundException);
    });
  });

  describe('findAll', () => {
    it('returns every attempt mapped to a response, newest first', async () => {
      const doc = makeAttemptDoc({ status: AttemptStatus.Sent });
      model.find.mockReturnValue({
        sort: jest.fn().mockReturnValue({ exec: jest.fn().mockResolvedValue([doc]) }),
      });

      const result = await service.findAll();

      expect(result).toHaveLength(1);
      expect(result[0]).toMatchObject({ id: 'a1', targetEmail: 'victim@example.com', status: AttemptStatus.Sent });
    });
  });
});
