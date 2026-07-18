import { ExecutionContext, UnauthorizedException } from '@nestjs/common';
import { InternalTokenGuard } from './internal-token.guard';

function contextWithToken(token?: string): ExecutionContext {
  return {
    switchToHttp: () => ({
      getRequest: () => ({ header: () => token }),
    }),
  } as any;
}

describe('InternalTokenGuard', () => {
  let guard: InternalTokenGuard;

  beforeEach(() => {
    const config = { get: jest.fn().mockReturnValue('shared-secret') };
    guard = new InternalTokenGuard(config as any);
  });

  it('allows a request carrying the correct token', () => {
    expect(guard.canActivate(contextWithToken('shared-secret'))).toBe(true);
  });

  it('rejects a request with the wrong token', () => {
    expect(() => guard.canActivate(contextWithToken('wrong'))).toThrow(UnauthorizedException);
  });

  it('rejects a request with no token', () => {
    expect(() => guard.canActivate(contextWithToken(undefined))).toThrow(UnauthorizedException);
  });
});
