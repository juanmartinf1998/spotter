import { Pressable, StyleSheet, View } from 'react-native';

import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import { formatDistance, type Place } from '@/lib/api';

const KIND_LABEL: Record<Place['kind'], string> = {
  Gym: 'Gym',
  PublicSpace: 'Public space',
};

type Props = {
  place: Place;
  selected?: boolean;
  onPress?: () => void;
};

export function PlaceCard({ place, selected = false, onPress }: Props) {
  return (
    <Pressable onPress={onPress} disabled={!onPress} accessibilityRole="button">
      <ThemedView type={selected ? 'backgroundSelected' : 'backgroundElement'} style={styles.card}>
        <View style={styles.header}>
          <ThemedText type="smallBold" style={styles.name} numberOfLines={1}>
            {place.name}
          </ThemedText>
          <ThemedText type="small" themeColor="textSecondary">
            {formatDistance(place.distanceMeters)}
          </ThemedText>
        </View>
        <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
          {KIND_LABEL[place.kind]} · {place.address}
        </ThemedText>
      </ThemedView>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  card: {
    padding: Spacing.three,
    borderRadius: Spacing.three,
    gap: Spacing.one,
  },
  header: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.two,
  },
  name: {
    flex: 1,
  },
});
