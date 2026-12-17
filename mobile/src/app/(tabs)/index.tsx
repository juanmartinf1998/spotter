import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import {
  ActivityIndicator,
  FlatList,
  Linking,
  Platform,
  Pressable,
  StyleSheet,
  View,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { PlaceCard } from '@/components/place-card';
import { isMapSupported, PlacesMap } from '@/components/places-map';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { BottomTabInset, MaxContentWidth, Spacing } from '@/constants/theme';
import { useCurrentLocation } from '@/hooks/use-current-location';
import { fetchNearbyPlaces, type Place } from '@/lib/api';

const RADIUS_KM = 10;

type PlacesState =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'success'; places: Place[] }
  | { status: 'error'; message: string };

export default function ExploreScreen() {
  const location = useCurrentLocation();
  const [places, setPlaces] = useState<PlacesState>({ status: 'idle' });
  const [reloadKey, setReloadKey] = useState(0);
  const [focusedPlaceId, setFocusedPlaceId] = useState<string | null>(null);

  const coords = location.status === 'loading' ? null : location.coords;
  const latitude = coords?.latitude;
  const longitude = coords?.longitude;

  useEffect(() => {
    if (latitude == null || longitude == null) return;

    const controller = new AbortController();
    setPlaces({ status: 'loading' });
    fetchNearbyPlaces({ latitude, longitude }, RADIUS_KM, controller.signal)
      .then((result) => setPlaces({ status: 'success', places: result }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setPlaces({
          status: 'error',
          message: error instanceof Error ? error.message : 'Something went wrong.',
        });
      });

    return () => controller.abort();
  }, [latitude, longitude, reloadKey]);

  return (
    <ThemedView style={styles.container}>
      <SafeAreaView style={styles.safeArea} edges={['top', 'left', 'right']}>
        <View style={styles.header}>
          <ThemedText type="subtitle">Explore</ThemedText>
          <ThemedText type="small" themeColor="textSecondary">
            Places to train within {RADIUS_KM} km
          </ThemedText>
        </View>

        {location.status === 'denied' && (
          <Banner
            text="Location is off, so we're showing places around central Buenos Aires."
            actionLabel={location.canAskAgain ? 'Allow location' : 'Open settings'}
            onAction={() => (location.canAskAgain ? location.retry() : Linking.openSettings())}
          />
        )}
        {location.status === 'error' && (
          <Banner
            text="We couldn't get your location. Showing central Buenos Aires."
            actionLabel="Try again"
            onAction={location.retry}
          />
        )}

        {isMapSupported && coords && (
          <View style={styles.mapContainer}>
            <PlacesMap
              center={coords}
              places={places.status === 'success' ? places.places : []}
              showsUserLocation={location.status === 'granted'}
              focusedPlaceId={focusedPlaceId}
              onSelectPlace={openPlace}
            />
          </View>
        )}

        <PlacesList
          state={places}
          focusedPlaceId={focusedPlaceId}
          onSelectPlace={(place) => {
            setFocusedPlaceId(place.id);
            openPlace(place);
          }}
          onRetry={() => setReloadKey((k) => k + 1)}
        />
      </SafeAreaView>
    </ThemedView>
  );
}

type PlacesListProps = {
  state: PlacesState;
  focusedPlaceId: string | null;
  onSelectPlace: (place: Place) => void;
  onRetry: () => void;
};

function openPlace(place: Place) {
  router.push({ pathname: '/places/[id]', params: { id: place.id } });
}

function PlacesList({ state, focusedPlaceId, onSelectPlace, onRetry }: PlacesListProps) {
  if (state.status === 'idle' || state.status === 'loading') {
    return (
      <View style={styles.centered}>
        <ActivityIndicator />
      </View>
    );
  }

  if (state.status === 'error') {
    return (
      <View style={styles.centered}>
        <ThemedText type="small" themeColor="textSecondary" style={styles.centerText}>
          {state.message}
        </ThemedText>
        <Pressable onPress={onRetry} accessibilityRole="button">
          <ThemedText type="linkPrimary">Try again</ThemedText>
        </Pressable>
      </View>
    );
  }

  return (
    <FlatList
      data={state.places}
      keyExtractor={(place) => place.id}
      renderItem={({ item }) => (
        <PlaceCard
          place={item}
          selected={item.id === focusedPlaceId}
          onPress={() => onSelectPlace(item)}
        />
      )}
      contentContainerStyle={styles.listContent}
      ListEmptyComponent={
        <ThemedText type="small" themeColor="textSecondary" style={styles.centerText}>
          No places nearby yet.
        </ThemedText>
      }
    />
  );
}

function Banner({
  text,
  actionLabel,
  onAction,
}: {
  text: string;
  actionLabel: string;
  onAction: () => void;
}) {
  return (
    <ThemedView type="backgroundSelected" style={styles.banner}>
      <ThemedText type="small" style={styles.bannerText}>
        {text}
      </ThemedText>
      <Pressable onPress={onAction} accessibilityRole="button">
        <ThemedText type="linkPrimary">{actionLabel}</ThemedText>
      </Pressable>
    </ThemedView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    flexDirection: 'row',
    justifyContent: 'center',
  },
  safeArea: {
    flex: 1,
    maxWidth: MaxContentWidth,
    paddingHorizontal: Spacing.three,
    gap: Spacing.three,
  },
  header: {
    // On web the tab bar floats over the top of the screen.
    paddingTop: Platform.OS === 'web' ? Spacing.six + Spacing.four : Spacing.three,
    gap: Spacing.one,
  },
  mapContainer: {
    height: '38%',
    borderRadius: Spacing.three,
    overflow: 'hidden',
  },
  banner: {
    padding: Spacing.three,
    borderRadius: Spacing.three,
    gap: Spacing.one,
  },
  bannerText: {
    flexShrink: 1,
  },
  listContent: {
    gap: Spacing.two,
    paddingBottom: BottomTabInset + Spacing.four,
  },
  centered: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    gap: Spacing.two,
  },
  centerText: {
    textAlign: 'center',
  },
});
