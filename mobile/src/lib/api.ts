import Constants from 'expo-constants';
import { Platform } from 'react-native';

const API_PORT = 5183;

/**
 * Resolves the API base URL.
 *
 * 1. EXPO_PUBLIC_API_URL wins when set (e.g. a deployed API).
 * 2. Otherwise, reuse the host that serves the Expo dev bundle, so a phone on the
 *    same Wi-Fi reaches the API running on your computer.
 * 3. Fall back to localhost (web, iOS simulator) or 10.0.2.2 (Android emulator).
 */
function resolveBaseUrl(): string {
  const fromEnv = process.env.EXPO_PUBLIC_API_URL;
  if (fromEnv) return fromEnv.replace(/\/$/, '');

  const hostUri = Constants.expoConfig?.hostUri; // e.g. "192.168.0.10:8081"
  const host = hostUri?.split(':')[0];
  if (host && Platform.OS !== 'web') return `http://${host}:${API_PORT}`;

  return Platform.OS === 'android' ? `http://10.0.2.2:${API_PORT}` : `http://localhost:${API_PORT}`;
}

export const API_BASE_URL = resolveBaseUrl();

export type PlaceKind = 'Gym' | 'PublicSpace';

export type Place = {
  id: string;
  name: string;
  kind: PlaceKind;
  address: string;
  latitude: number;
  longitude: number;
  distanceMeters: number | null;
};

export class ApiError extends Error {
  constructor(
    message: string,
    readonly status?: number,
  ) {
    super(message);
  }
}

async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, { signal });
  } catch (error) {
    if (signal?.aborted) throw error;
    throw new ApiError(`Can't reach the Spotter API at ${API_BASE_URL}.`);
  }

  if (!response.ok) {
    throw new ApiError(`Request failed (${response.status}).`, response.status);
  }

  return (await response.json()) as T;
}

export function fetchNearbyPlaces(
  coords: { latitude: number; longitude: number },
  radiusKm: number,
  signal?: AbortSignal,
): Promise<Place[]> {
  const query = new URLSearchParams({
    lat: String(coords.latitude),
    lng: String(coords.longitude),
    radiusKm: String(radiusKm),
  });
  return getJson<Place[]>(`/places?${query}`, signal);
}

export function formatDistance(meters: number | null): string {
  if (meters == null) return '';
  return meters < 1000 ? `${Math.round(meters)} m` : `${(meters / 1000).toFixed(1)} km`;
}
