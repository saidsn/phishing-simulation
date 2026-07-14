import { Injectable, Logger, NotFoundException } from '@nestjs/common';
import { InjectModel } from '@nestjs/mongoose';
import { Model } from 'mongoose';
import { randomUUID } from 'crypto';
import { Attempt, AttemptDocument, AttemptStatus } from './schemas/attempt.schema';
import { SimulationClient } from './simulation.client';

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

@Injectable()
export class AttemptsService {
  private readonly logger = new Logger(AttemptsService.name);

  constructor(
    @InjectModel(Attempt.name) private readonly attemptModel: Model<AttemptDocument>,
    private readonly simulationClient: SimulationClient,
  ) {}

  /**
   * Records a new attempt, then asks the .NET service to send the email and
   * reflects the outcome in the attempt's status. A send failure is captured on
   * the attempt rather than propagated as an error to the caller.
   */
  async create(createdBy: string, targetEmail: string): Promise<AttemptResponse> {
    const attempt = await this.attemptModel.create({
      targetEmail,
      trackingId: randomUUID(),
      status: AttemptStatus.Created,
      createdBy,
    });

    try {
      await this.simulationClient.sendPhishingEmail(attempt.trackingId, attempt.targetEmail);
      attempt.status = AttemptStatus.Sent;
      attempt.sentAt = new Date();
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Unknown error';
      this.logger.error(`Send failed for ${attempt.trackingId}: ${message}`);
      attempt.status = AttemptStatus.Failed;
      attempt.error = message;
    }

    await attempt.save();
    return this.toResponse(attempt);
  }

  async findAll(): Promise<AttemptResponse[]> {
    const attempts = await this.attemptModel.find().sort({ createdAt: -1 }).exec();
    return attempts.map((a) => this.toResponse(a));
  }

  /**
   * Marks the attempt behind a tracking link as clicked. Idempotent: a second
   * click keeps the first click's timestamp.
   */
  async markClicked(trackingId: string): Promise<void> {
    const attempt = await this.attemptModel.findOne({ trackingId }).exec();
    if (!attempt) {
      throw new NotFoundException('Unknown tracking id');
    }

    if (attempt.status !== AttemptStatus.Clicked) {
      attempt.status = AttemptStatus.Clicked;
      attempt.clickedAt = new Date();
      await attempt.save();
      this.logger.log(`Attempt ${trackingId} marked as clicked`);
    }
  }

  private toResponse(attempt: AttemptDocument): AttemptResponse {
    return {
      id: attempt.id,
      targetEmail: attempt.targetEmail,
      status: attempt.status,
      clicked: attempt.status === AttemptStatus.Clicked,
      sentAt: attempt.sentAt,
      clickedAt: attempt.clickedAt,
      error: attempt.error,
      createdAt: (attempt as unknown as { createdAt: Date }).createdAt,
    };
  }
}
