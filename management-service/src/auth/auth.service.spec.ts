import { UnauthorizedException } from '@nestjs/common';
import * as bcrypt from 'bcryptjs';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let usersService: { create: jest.Mock; findByEmail: jest.Mock };
  let jwtService: { sign: jest.Mock };
  let service: AuthService;

  beforeEach(() => {
    usersService = { create: jest.fn(), findByEmail: jest.fn() };
    jwtService = { sign: jest.fn().mockReturnValue('signed-token') };
    service = new AuthService(usersService as any, jwtService as any);
  });

  describe('register', () => {
    it('stores a bcrypt hash (never the plaintext) and returns a token', async () => {
      usersService.create.mockResolvedValue({ id: 'u1', email: 'admin@example.com' });

      const result = await service.register({ email: 'admin@example.com', password: 'password123' });

      const [, passwordHash] = usersService.create.mock.calls[0];
      expect(passwordHash).not.toBe('password123');
      expect(await bcrypt.compare('password123', passwordHash)).toBe(true);
      expect(result).toEqual({
        accessToken: 'signed-token',
        user: { id: 'u1', email: 'admin@example.com' },
      });
    });
  });

  describe('login', () => {
    it('returns a token for valid credentials and looks the user up lowercased', async () => {
      const passwordHash = await bcrypt.hash('password123', 12);
      usersService.findByEmail.mockResolvedValue({ id: 'u1', email: 'admin@example.com', passwordHash });

      const result = await service.login({ email: 'ADMIN@example.com', password: 'password123' });

      expect(usersService.findByEmail).toHaveBeenCalledWith('admin@example.com');
      expect(result.accessToken).toBe('signed-token');
    });

    it('throws Unauthorized when the password is wrong', async () => {
      const passwordHash = await bcrypt.hash('password123', 12);
      usersService.findByEmail.mockResolvedValue({ id: 'u1', email: 'admin@example.com', passwordHash });

      await expect(service.login({ email: 'admin@example.com', password: 'wrong' })).rejects.toBeInstanceOf(
        UnauthorizedException,
      );
    });

    it('throws Unauthorized when the account does not exist', async () => {
      usersService.findByEmail.mockResolvedValue(null);

      await expect(service.login({ email: 'nobody@example.com', password: 'password123' })).rejects.toBeInstanceOf(
        UnauthorizedException,
      );
    });
  });
});
