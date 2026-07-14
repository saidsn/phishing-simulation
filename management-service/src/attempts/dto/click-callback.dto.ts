import { IsString, IsNotEmpty } from 'class-validator';

/** Body the .NET service posts to the internal click callback. */
export class ClickCallbackDto {
  @IsString()
  @IsNotEmpty()
  trackingId: string;
}
