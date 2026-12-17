import * as SecureStore from 'expo-secure-store';

const KEY = 'spotter.token';

/** Stores the JWT in the iOS Keychain / Android Keystore. */
export const tokenStorage = {
  get: () => SecureStore.getItemAsync(KEY),
  set: (token: string) => SecureStore.setItemAsync(KEY, token),
  clear: () => SecureStore.deleteItemAsync(KEY),
};
