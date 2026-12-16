import Constants from 'expo-constants';
import { useEffect, useRef } from 'react';
import { Platform, StyleSheet } from 'react-native';
import MapView, { Marker, PROVIDER_DEFAULT, PROVIDER_GOOGLE, type Region } from 'react-native-maps';

import type { Coords } from '@/hooks/use-current-location';
import type { Place } from '@/lib/api';

const hasGoogleMapsKey = Boolean(Constants.expoConfig?.extra?.hasGoogleMapsKey);

// Android always renders Google Maps. iOS uses Google Maps when a key is configured,
// otherwise Apple Maps so the app still works in development.
const provider = Platform.OS === 'android' || hasGoogleMapsKey ? PROVIDER_GOOGLE : PROVIDER_DEFAULT;

const DELTA = 0.08; // roughly 9 km across

type Props = {
  center: Coords;
  places: Place[];
  showsUserLocation: boolean;
  focusedPlaceId?: string | null;
  onSelectPlace?: (place: Place) => void;
};

export function PlacesMap({
  center,
  places,
  showsUserLocation,
  focusedPlaceId,
  onSelectPlace,
}: Props) {
  const mapRef = useRef<MapView>(null);

  // Re-center when the location (or the fallback) changes.
  useEffect(() => {
    mapRef.current?.animateToRegion(toRegion(center), 400);
  }, [center]);

  // Zoom in on a place picked from the list.
  useEffect(() => {
    const place = places.find((p) => p.id === focusedPlaceId);
    if (place) mapRef.current?.animateToRegion(toRegion(place, DELTA / 4), 400);
  }, [focusedPlaceId, places]);

  return (
    <MapView
      ref={mapRef}
      provider={provider}
      style={styles.map}
      initialRegion={toRegion(center)}
      showsUserLocation={showsUserLocation}
      showsMyLocationButton={showsUserLocation}
      toolbarEnabled={false}>
      {places.map((place) => (
        <Marker
          key={place.id}
          coordinate={{ latitude: place.latitude, longitude: place.longitude }}
          title={place.name}
          description={place.address}
          onCalloutPress={() => onSelectPlace?.(place)}
        />
      ))}
    </MapView>
  );
}

function toRegion(coords: Coords, delta = DELTA): Region {
  return {
    latitude: coords.latitude,
    longitude: coords.longitude,
    latitudeDelta: delta,
    longitudeDelta: delta,
  };
}

const styles = StyleSheet.create({
  map: {
    flex: 1,
  },
});

export const isMapSupported = true;
