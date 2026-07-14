import { Prop, Schema, SchemaFactory } from '@nestjs/mongoose';
import { HydratedDocument } from 'mongoose';

export type AttemptDocument = HydratedDocument<Attempt>;

/** Lifecycle of a single phishing attempt. */
export enum AttemptStatus {
  Created = 'created',
  Sent = 'sent',
  Clicked = 'clicked',
  Failed = 'failed',
}

@Schema({ timestamps: true })
export class Attempt {
  @Prop({ required: true, lowercase: true, trim: true })
  targetEmail: string;

  /**
   * Public, opaque identifier embedded in the tracking link. Indexed and unique
   * so a click can be attributed to exactly one attempt.
   */
  @Prop({ required: true, unique: true, index: true })
  trackingId: string;

  @Prop({
    required: true,
    enum: AttemptStatus,
    default: AttemptStatus.Created,
  })
  status: AttemptStatus;

  /** Id of the administrator who triggered the attempt. */
  @Prop({ required: true })
  createdBy: string;

  @Prop()
  sentAt?: Date;

  @Prop()
  clickedAt?: Date;

  /** Populated when a send fails, to explain the "failed" status. */
  @Prop()
  error?: string;
}

export const AttemptSchema = SchemaFactory.createForClass(Attempt);
