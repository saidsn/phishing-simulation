import { Prop, Schema, SchemaFactory } from '@nestjs/mongoose';
import { HydratedDocument } from 'mongoose';

export type AttemptDocument = HydratedDocument<Attempt>;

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

  @Prop({ required: true, unique: true, index: true })
  trackingId: string;

  @Prop({
    required: true,
    enum: AttemptStatus,
    default: AttemptStatus.Created,
  })
  status: AttemptStatus;

  @Prop({ required: true })
  createdBy: string;

  @Prop()
  sentAt?: Date;

  @Prop()
  clickedAt?: Date;

  @Prop()
  error?: string;

  createdAt: Date;

  updatedAt: Date;
}

export const AttemptSchema = SchemaFactory.createForClass(Attempt);
