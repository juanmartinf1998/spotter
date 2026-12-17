import { useFocusEffect } from 'expo-router';
import { useCallback, useEffect, useRef, useState } from 'react';

export type QueryState<T> =
  | { status: 'loading'; data?: T }
  | { status: 'success'; data: T }
  | { status: 'error'; error: string; data?: T };

/**
 * Runs an async fetch on mount and whenever `deps` change, with abort on unmount.
 * Keeps the previous data while reloading so screens don't flash, and refetches when the
 * screen comes back into focus (e.g. after creating a session on another screen).
 */
export function useApiQuery<T>(fetcher: (signal: AbortSignal) => Promise<T>, deps: unknown[]) {
  const [state, setState] = useState<QueryState<T>>({ status: 'loading' });
  const [version, setVersion] = useState(0);

  const run = useCallback(fetcher, deps);

  useEffect(() => {
    const controller = new AbortController();
    setState((prev) => ({ status: 'loading', data: prev.data }));
    run(controller.signal)
      .then((data) => setState({ status: 'success', data }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setState((prev) => ({
          status: 'error',
          error: error instanceof Error ? error.message : 'Something went wrong.',
          data: prev.data,
        }));
      });
    return () => controller.abort();
  }, [run, version]);

  const reload = useCallback(() => setVersion((v) => v + 1), []);

  const focusedOnce = useRef(false);
  useFocusEffect(
    useCallback(() => {
      if (focusedOnce.current) reload();
      focusedOnce.current = true;
    }, [reload]),
  );

  return { ...state, reload, setData: (data: T) => setState({ status: 'success', data }) };
}
