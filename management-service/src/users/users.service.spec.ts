import { ConflictException } from '@nestjs/common';
import { UsersService } from './users.service';

describe('UsersService', () => {
  let model: { create: jest.Mock; findOne: jest.Mock };
  let service: UsersService;

  beforeEach(() => {
    model = { create: jest.fn(), findOne: jest.fn() };
    service = new UsersService(model as any);
  });

  it('creates and returns a user', async () => {
    const doc = { id: 'u1', email: 'admin@example.com' };
    model.create.mockResolvedValue(doc);

    const result = await service.create('admin@example.com', 'hash');

    expect(result).toBe(doc);
    expect(model.create).toHaveBeenCalledWith({ email: 'admin@example.com', passwordHash: 'hash' });
  });

  it('maps a duplicate-key error (E11000) to a ConflictException', async () => {
    model.create.mockRejectedValue({ code: 11000 });

    await expect(service.create('admin@example.com', 'hash')).rejects.toBeInstanceOf(ConflictException);
  });

  it('rethrows unexpected errors', async () => {
    const error = new Error('database unavailable');
    model.create.mockRejectedValue(error);

    await expect(service.create('admin@example.com', 'hash')).rejects.toBe(error);
  });

  it('findByEmail queries the model by email', async () => {
    const exec = jest.fn().mockResolvedValue(null);
    model.findOne.mockReturnValue({ exec });

    await service.findByEmail('admin@example.com');

    expect(model.findOne).toHaveBeenCalledWith({ email: 'admin@example.com' });
    expect(exec).toHaveBeenCalled();
  });
});
