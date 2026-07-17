import { Body, Controller, HttpCode, HttpStatus, Post, UseGuards } from '@nestjs/common';
import { ApiHeader, ApiTags } from '@nestjs/swagger';
import { AttemptsService } from './attempts.service';
import { ClickCallbackDto } from './dto/click-callback.dto';
import { InternalTokenGuard } from './internal-token.guard';

@ApiTags('internal')
@ApiHeader({ name: 'x-internal-token', required: true })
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
