const KEY = 'spotter.token';

/** SecureStore has no web support, so web keeps the token in localStorage. */
export const tokenStorage = {
  get: async () => (typeof localStorage === 'undefined' ? null : localStorage.getItem(KEY)),
  set: async (token: string) => localStorage.setItem(KEY, token),
  clear: async () => localStorage.removeItem(KEY),
};
