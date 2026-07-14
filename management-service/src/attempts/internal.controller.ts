import { Body, Controller, HttpCode, HttpStatus, Post, UseGuards } from '@nestjs/common';
import { AttemptsService } from './attempts.service';
import { ClickCallbackDto } from './dto/click-callback.dto';
import { InternalTokenGuard } from './internal-token.guard';

/**
 * Internal, service-to-service endpoints. Not for the frontend — the .NET service
 * calls these with the shared internal token when a tracking link is opened.
 */
@Controller('internal/attempts')
@UseGuards(InternalTokenGuard)
export class InternalController {
  constructor(private readonly attemptsService: AttemptsService) {}

  @Post('clicked')
  @HttpCode(HttpStatus.NO_CONTENT)
  async markClicked(@Body() dto: ClickCallbackDto): Promise<void> {
    await this.attemptsService.markClicked(dto.trackingId);
  }
}
