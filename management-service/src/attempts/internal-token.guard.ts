import { CanActivate, ExecutionContext, Injectable, UnauthorizedException } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { Request } from 'express';

/**
 * Authenticates service-to-service calls from the .NET service using a shared
 * secret sent in the `x-internal-token` header. These endpoints are never
 * exposed to end users.
 */
@Injectable()
export class InternalTokenGuard implements CanActivate {
  constructor(private readonly config: ConfigService) {}

  canActivate(context: ExecutionContext): boolean {
    const request = context.switchToHttp().getRequest<Request>();
    const provided = request.header('x-internal-token');
    const expected = this.config.get<string>('internalToken');

    if (!provided || provided !== expected) {
      throw new UnauthorizedException('Invalid internal token');
    }
    return true;
  }
}
