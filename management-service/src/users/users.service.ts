import { Injectable, ConflictException } from '@nestjs/common';
import { InjectModel } from '@nestjs/mongoose';
import { Model } from 'mongoose';
import { User, UserDocument } from './schemas/user.schema';

/** MongoDB duplicate-key error code, raised when the unique index is violated. */
const DUPLICATE_KEY_ERROR = 11000;

@Injectable()
export class UsersService {
  constructor(@InjectModel(User.name) private readonly userModel: Model<UserDocument>) {}

  async create(email: string, passwordHash: string): Promise<UserDocument> {
    // Rely on the unique index rather than a check-then-insert, so two
    // concurrent registrations can't both slip through. A duplicate surfaces as
    // a Mongo E11000 error, which we map to a clean 409.
    try {
      return await this.userModel.create({ email, passwordHash });
    } catch (err) {
      if (this.isDuplicateKeyError(err)) {
        throw new ConflictException('An account with this email already exists');
      }
      throw err;
    }
  }

  private isDuplicateKeyError(err: unknown): boolean {
    return typeof err === 'object' && err !== null && (err as { code?: number }).code === DUPLICATE_KEY_ERROR;
  }

  findByEmail(email: string): Promise<UserDocument | null> {
    return this.userModel.findOne({ email }).exec();
  }
}
