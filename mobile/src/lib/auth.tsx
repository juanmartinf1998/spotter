import { createContext, use, useCallback, useEffect, useMemo, useState, type ReactNode } from 'react';

import * as api from '@/lib/api';
import { tokenStorage } from '@/lib/token-storage';

type Session = { token: string; user: api.User };

type AuthContextValue = {
  session: Session | null;
  /** True while the saved token is being checked on startup. */
  isLoading: boolean;
  signIn: (email: string, password: string) => Promise<void>;
  signUp: (input: Parameters<typeof api.register>[0]) => Promise<void>;
  signOut: () => Promise<void>;
};

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Restore the session from the saved token, if it is still valid.
  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const token = await tokenStorage.get();
        if (!token) return;
        const user = await api.fetchMe(token);
        if (!cancelled) setSession({ token, user });
      } catch (error) {
        // An expired or rejected token signs the user out; a network error keeps the token.
        if (error instanceof api.ApiError && error.status === 401) await tokenStorage.clear();
      } finally {
        if (!cancelled) setIsLoading(false);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, []);

  const startSession = useCallback(async ({ token, user }: api.AuthResponse) => {
    await tokenStorage.set(token);
    setSession({ token, user });
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({
      session,
      isLoading,
      signIn: async (email, password) => startSession(await api.login(email, password)),
      signUp: async (input) => startSession(await api.register(input)),
      signOut: async () => {
        await tokenStorage.clear();
        setSession(null);
      },
    }),
    [session, isLoading, startSession],
  );

  return <AuthContext value={value}>{children}</AuthContext>;
}

export function useAuth(): AuthContextValue {
  const context = use(AuthContext);
  if (!context) throw new Error('useAuth must be used inside <AuthProvider>.');
  return context;
}
