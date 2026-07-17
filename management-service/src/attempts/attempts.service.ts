import { Injectable, Logger, NotFoundException } from '@nestjs/common';
import { InjectModel } from '@nestjs/mongoose';
import { Model } from 'mongoose';
import { randomUUID } from 'crypto';
import { Attempt, AttemptDocument, AttemptStatus } from './schemas/attempt.schema';
import { AttemptResponse } from './attempt-response';
import { AttemptsEventsService } from './attempts-events.service';
import { SimulationClient } from './simulation.client';

@Injectable()
export class AttemptsService {
  private readonly logger = new Logger(AttemptsService.name);

  constructor(
    @InjectModel(Attempt.name) private readonly attemptModel: Model<AttemptDocument>,
    private readonly simulationClient: SimulationClient,
    private readonly events: AttemptsEventsService,
  ) {}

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
    const response = this.toResponse(attempt);
    this.events.publish(response);
    return response;
  }

  async findAll(): Promise<AttemptResponse[]> {
    const attempts = await this.attemptModel.find().sort({ createdAt: -1 }).exec();
    return attempts.map((a) => this.toResponse(a));
  }

  async markClicked(trackingId: string): Promise<void> {
    const attempt = await this.attemptModel.findOne({ trackingId }).exec();
    if (!attempt) {
      throw new NotFoundException('Unknown tracking id');
    }

    if (attempt.status !== AttemptStatus.Clicked) {
      attempt.status = AttemptStatus.Clicked;
      attempt.clickedAt = new Date();
      await attempt.save();
      this.events.publish(this.toResponse(attempt));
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
      createdAt: attempt.createdAt,
    };
  }
}
