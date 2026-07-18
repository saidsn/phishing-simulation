import { act, renderHook } from '@testing-library/react';
import { beforeEach, describe, expect, it } from 'vitest';
import { AuthProvider, useAuth } from './AuthContext';

const session = { accessToken: 'jwt-abc', user: { id: 'u1', email: 'admin@example.com' } };

describe('AuthContext', () => {
  beforeEach(() => localStorage.clear());

  it('starts unauthenticated with no stored session', () => {
    const { result } = renderHook(() => useAuth(), { wrapper: AuthProvider });

    expect(result.current.isAuthenticated).toBe(false);
    expect(result.current.user).toBeNull();
  });

  it('signIn persists the session and marks the user authenticated', () => {
    const { result } = renderHook(() => useAuth(), { wrapper: AuthProvider });

    act(() => result.current.signIn(session));

    expect(result.current.isAuthenticated).toBe(true);
    expect(result.current.user).toEqual(session.user);
    expect(localStorage.getItem('phishsim.token')).toBe('jwt-abc');
  });

  it('signOut clears the session', () => {
    const { result } = renderHook(() => useAuth(), { wrapper: AuthProvider });
    act(() => result.current.signIn(session));

    act(() => result.current.signOut());

    expect(result.current.isAuthenticated).toBe(false);
    expect(localStorage.getItem('phishsim.token')).toBeNull();
  });

  it('restores an existing session from storage on mount', () => {
    localStorage.setItem('phishsim.token', 'jwt-abc');
    localStorage.setItem('phishsim.user', JSON.stringify(session.user));

    const { result } = renderHook(() => useAuth(), { wrapper: AuthProvider });

    expect(result.current.isAuthenticated).toBe(true);
    expect(result.current.user).toEqual(session.user);
  });
});
