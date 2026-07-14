import { IsEmail } from 'class-validator';

export class CreateAttemptDto {
  @IsEmail()
  targetEmail: string;
}
