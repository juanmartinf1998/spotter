import { router } from 'expo-router';
import { Pressable, StyleSheet, View } from 'react-native';

import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import type { SessionSummary } from '@/lib/api';
import { formatDuration, formatLevel, formatSessionTime } from '@/lib/format';

export function SessionCard({
  session,
  showPlace = false,
}: {
  session: SessionSummary;
  showPlace?: boolean;
}) {
  const spotsLeft = session.capacity - session.participantCount;
  const badge = session.isOrganizer
    ? 'Organizer'
    : session.isJoined
      ? 'Going'
      : spotsLeft <= 0
        ? 'Full'
        : null;

  return (
    <Pressable
      onPress={() => router.push({ pathname: '/sessions/[id]', params: { id: session.id } })}
      accessibilityRole="button"
      style={({ pressed }) => pressed && styles.pressed}>
      <ThemedView type="backgroundElement" style={styles.card}>
        <View style={styles.row}>
          <ThemedText type="smallBold" style={styles.flex} numberOfLines={1}>
            {session.discipline}
            {showPlace ? ` · ${session.placeName}` : ''}
          </ThemedText>
          {badge ? (
            <ThemedView type="backgroundSelected" style={styles.badge}>
              <ThemedText type="small">{badge}</ThemedText>
            </ThemedView>
          ) : null}
        </View>
        <ThemedText type="small">{formatSessionTime(session.startsAt)}</ThemedText>
        <ThemedText type="small" themeColor="textSecondary">
          {formatDuration(session.durationMin)} · {formatLevel(session.level)} ·{' '}
          {session.participantCount}/{session.capacity} going
        </ThemedText>
      </ThemedView>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  card: {
    padding: Spacing.three,
    borderRadius: Spacing.three,
    gap: Spacing.half,
  },
  row: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.two,
  },
  flex: {
    flex: 1,
  },
  badge: {
    paddingHorizontal: Spacing.two,
    borderRadius: 999,
  },
  pressed: {
    opacity: 0.7,
  },
});
