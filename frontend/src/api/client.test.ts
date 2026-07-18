import { AxiosError } from 'axios';
import { beforeEach, describe, expect, it } from 'vitest';
import { clearSession, getStoredUser, getToken, storeSession, toErrorMessage } from './client';

describe('session storage', () => {
  beforeEach(() => localStorage.clear());

  it('stores and reads back the token and user', () => {
    storeSession('jwt-abc', { id: 'u1', email: 'admin@example.com' });

    expect(getToken()).toBe('jwt-abc');
    expect(getStoredUser()).toEqual({ id: 'u1', email: 'admin@example.com' });
  });

  it('returns no stored user when the token is absent', () => {
    localStorage.setItem('phishsim.user', JSON.stringify({ id: 'u1', email: 'admin@example.com' }));

    expect(getStoredUser()).toBeNull();
  });

  it('returns no stored user when the stored json is corrupt', () => {
    localStorage.setItem('phishsim.token', 'jwt-abc');
    localStorage.setItem('phishsim.user', 'not-json');

    expect(getStoredUser()).toBeNull();
  });

  it('clearSession removes both token and user', () => {
    storeSession('jwt-abc', { id: 'u1', email: 'admin@example.com' });

    clearSession();

    expect(getToken()).toBeNull();
    expect(getStoredUser()).toBeNull();
  });
});

describe('toErrorMessage', () => {
  it('extracts a string message from an axios error', () => {
    const error = new AxiosError('network error');
    error.response = { data: { message: 'Email already exists' } } as never;

    expect(toErrorMessage(error)).toBe('Email already exists');
  });

  it('joins an array of validation messages', () => {
    const error = new AxiosError('network error');
    error.response = { data: { message: ['email must be an email', 'password too short'] } } as never;

    expect(toErrorMessage(error)).toBe('email must be an email, password too short');
  });

  it('falls back to the given message for non-axios errors', () => {
    expect(toErrorMessage(new Error('boom'), 'Something went wrong')).toBe('Something went wrong');
  });
});
