import { Body, Controller, Get, Post, Req, UseGuards } from '@nestjs/common';
import { Request } from 'express';
import { JwtAuthGuard } from '../auth/jwt-auth.guard';
import { AttemptsService } from './attempts.service';
import { CreateAttemptDto } from './dto/create-attempt.dto';

interface AuthenticatedRequest extends Request {
  user: { userId: string; email: string };
}

@Controller('attempts')
@UseGuards(JwtAuthGuard)
export class AttemptsController {
  constructor(private readonly attemptsService: AttemptsService) {}

  @Post()
  create(@Body() dto: CreateAttemptDto, @Req() req: AuthenticatedRequest) {
    return this.attemptsService.create(req.user.userId, dto.targetEmail);
  }

  @Get()
  findAll() {
    return this.attemptsService.findAll();
  }
}
