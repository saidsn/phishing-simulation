import { IsString, IsNotEmpty } from 'class-validator';

export class ClickCallbackDto {
  @IsString()
  @IsNotEmpty()
  trackingId: string;
}
