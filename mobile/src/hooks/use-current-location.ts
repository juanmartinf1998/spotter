import * as Location from 'expo-location';
import { useCallback, useEffect, useState } from 'react';

export type Coords = { latitude: number; longitude: number };

/** Used when the user denies location access: Obelisco, Buenos Aires. */
export const FALLBACK_COORDS: Coords = { latitude: -34.6037, longitude: -58.3816 };

type LocationState =
  | { status: 'loading' }
  | { status: 'granted'; coords: Coords }
  | { status: 'denied'; coords: Coords; canAskAgain: boolean }
  | { status: 'error'; coords: Coords; message: string };

/**
 * Asks for foreground location permission and returns the device position.
 * Falls back to FALLBACK_COORDS so the app is still usable without permission.
 */
export function useCurrentLocation() {
  const [state, setState] = useState<LocationState>({ status: 'loading' });

  const locate = useCallback(async () => {
    setState({ status: 'loading' });
    try {
      const permission = await Location.requestForegroundPermissionsAsync();
      if (permission.status !== Location.PermissionStatus.GRANTED) {
        setState({ status: 'denied', coords: FALLBACK_COORDS, canAskAgain: permission.canAskAgain });
        return;
      }

      // A cached position shows results right away; then refine with a fresh fix.
      const last = await Location.getLastKnownPositionAsync({ maxAge: 5 * 60_000 });
      if (last) setState({ status: 'granted', coords: pick(last) });

      const current = await Location.getCurrentPositionAsync({
        accuracy: Location.Accuracy.Balanced,
      });
      setState({ status: 'granted', coords: pick(current) });
    } catch (error) {
      setState({
        status: 'error',
        coords: FALLBACK_COORDS,
        message: error instanceof Error ? error.message : 'Unknown location error',
      });
    }
  }, []);

  useEffect(() => {
    void locate();
  }, [locate]);

  return { ...state, retry: locate };
}

function pick(position: Location.LocationObject): Coords {
  return { latitude: position.coords.latitude, longitude: position.coords.longitude };
}
