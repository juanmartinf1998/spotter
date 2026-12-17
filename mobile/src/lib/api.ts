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

export type Level = 'Beginner' | 'Intermediate' | 'Advanced';

export const LEVELS: { value: Level; label: string }[] = [
  { value: 'Beginner', label: 'Beginner' },
  { value: 'Intermediate', label: 'Intermediate' },
  { value: 'Advanced', label: 'Advanced' },
];

export type Discipline = { id: number; name: string };

export type User = {
  id: string;
  email: string;
  displayName: string;
  level: Level;
  disciplines: Discipline[];
};

export type AuthResponse = { token: string; expiresAt: string; user: User };

export class ApiError extends Error {
  constructor(
    message: string,
    readonly status?: number,
    /** Field errors from an ASP.NET validation problem, keyed by field name. */
    readonly fieldErrors: Record<string, string[]> = {},
  ) {
    super(message);
  }
}

type RequestOptions = {
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE';
  body?: unknown;
  token?: string | null;
  signal?: AbortSignal;
};

async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const { method = 'GET', body, token, signal } = options;
  const headers: Record<string, string> = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = `Bearer ${token}`;

  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
      signal,
    });
  } catch (error) {
    if (signal?.aborted) throw error;
    throw new ApiError(`Can't reach the Spotter API at ${API_BASE_URL}.`);
  }

  if (!response.ok) {
    // ASP.NET returns RFC 7807 problem details: { title, errors? }.
    const problem = (await response.json().catch(() => null)) as {
      title?: string;
      errors?: Record<string, string[]>;
    } | null;
    const fieldErrors = problem?.errors ?? {};
    const firstFieldError = Object.values(fieldErrors)[0]?.[0];
    throw new ApiError(
      firstFieldError ?? problem?.title ?? `Request failed (${response.status}).`,
      response.status,
      fieldErrors,
    );
  }

  if (response.status === 204) return undefined as T;
  return (await response.json()) as T;
}

function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  return request<T>(path, { signal });
}

export function register(input: {
  email: string;
  password: string;
  displayName: string;
  level: Level;
  disciplineIds: number[];
}): Promise<AuthResponse> {
  return request<AuthResponse>('/auth/register', { method: 'POST', body: input });
}

export function login(email: string, password: string): Promise<AuthResponse> {
  return request<AuthResponse>('/auth/login', { method: 'POST', body: { email, password } });
}

export function fetchMe(token: string): Promise<User> {
  return request<User>('/me', { token });
}

export function fetchPlace(id: string, signal?: AbortSignal): Promise<Place> {
  return getJson<Place>(`/places/${id}`, signal);
}

export type Person = { id: string; displayName: string; level: Level };

export type PlacePerson = Person & {
  disciplines: string[];
  sessionCount: number;
  sameLevel: boolean;
  sharedDisciplines: string[];
};

export type SessionSummary = {
  id: string;
  placeId: string;
  placeName: string;
  discipline: string;
  startsAt: string;
  durationMin: number;
  level: Level | null;
  capacity: number;
  participantCount: number;
  isJoined: boolean;
  isOrganizer: boolean;
};

export type SessionDetail = {
  id: string;
  placeId: string;
  placeName: string;
  placeAddress: string;
  discipline: string;
  startsAt: string;
  durationMin: number;
  level: Level | null;
  capacity: number;
  description: string | null;
  organizer: Person;
  participants: Person[];
  isJoined: boolean;
  isOrganizer: boolean;
  isCancelled: boolean;
};

export type CreateSessionInput = {
  placeId: string;
  disciplineId: number;
  startsAt: string;
  durationMin: number;
  level: Level | null;
  capacity: number;
  description: string | null;
};

export function fetchPlacePeople(token: string, placeId: string, signal?: AbortSignal) {
  return request<PlacePerson[]>(`/places/${placeId}/people`, { token, signal });
}

export function fetchPlaceSessions(token: string, placeId: string, signal?: AbortSignal) {
  return request<SessionSummary[]>(`/places/${placeId}/sessions`, { token, signal });
}

export function fetchMySessions(token: string, signal?: AbortSignal) {
  return request<SessionSummary[]>('/me/sessions', { token, signal });
}

export function fetchSession(token: string, id: string, signal?: AbortSignal) {
  return request<SessionDetail>(`/sessions/${id}`, { token, signal });
}

export function createSession(token: string, input: CreateSessionInput) {
  return request<SessionDetail>('/sessions', { method: 'POST', body: input, token });
}

export function joinSession(token: string, id: string) {
  return request<SessionDetail>(`/sessions/${id}/join`, { method: 'POST', token });
}

export function leaveSession(token: string, id: string) {
  return request<SessionDetail>(`/sessions/${id}/join`, { method: 'DELETE', token });
}

export function cancelSession(token: string, id: string) {
  return request<void>(`/sessions/${id}`, { method: 'DELETE', token });
}

export function fetchDisciplines(signal?: AbortSignal): Promise<Discipline[]> {
  return getJson<Discipline[]>('/disciplines', signal);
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
