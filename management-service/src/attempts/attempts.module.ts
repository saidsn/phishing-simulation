import { Module } from '@nestjs/common';
import { MongooseModule } from '@nestjs/mongoose';
import { HttpModule } from '@nestjs/axios';
import { Attempt, AttemptSchema } from './schemas/attempt.schema';
import { AttemptsService } from './attempts.service';
import { AttemptsController } from './attempts.controller';
import { InternalController } from './internal.controller';
import { AttemptsEventsService } from './attempts-events.service';
import { SimulationClient } from './simulation.client';

@Module({
  imports: [
    MongooseModule.forFeature([{ name: Attempt.name, schema: AttemptSchema }]),
    HttpModule,
  ],
  providers: [AttemptsService, SimulationClient, AttemptsEventsService],
  controllers: [AttemptsController, InternalController],
})
export class AttemptsModule {}
