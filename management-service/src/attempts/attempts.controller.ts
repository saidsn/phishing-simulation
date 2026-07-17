import { Body, Controller, Get, MessageEvent, Post, Req, Sse, UseGuards } from '@nestjs/common';
import { ApiBearerAuth, ApiTags } from '@nestjs/swagger';
import { Request } from 'express';
import { map, Observable } from 'rxjs';
import { JwtAuthGuard } from '../auth/jwt-auth.guard';
import { AttemptsService } from './attempts.service';
import { AttemptsEventsService } from './attempts-events.service';
import { CreateAttemptDto } from './dto/create-attempt.dto';

interface AuthenticatedRequest extends Request {
  user: { userId: string; email: string };
}

@ApiTags('attempts')
@ApiBearerAuth()
@Controller('attempts')
@UseGuards(JwtAuthGuard)
export class AttemptsController {
  constructor(
    private readonly attemptsService: AttemptsService,
    private readonly attemptsEvents: AttemptsEventsService,
  ) {}

  @Post()
  create(@Body() dto: CreateAttemptDto, @Req() req: AuthenticatedRequest) {
    return this.attemptsService.create(req.user.userId, dto.targetEmail);
  }

  @Get()
  findAll() {
    return this.attemptsService.findAll();
  }

  @Sse('stream')
  stream(): Observable<MessageEvent> {
    return this.attemptsEvents.stream().pipe(map((attempt) => ({ data: attempt })));
  }
}
