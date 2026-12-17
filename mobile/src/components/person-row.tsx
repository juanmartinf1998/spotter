import { StyleSheet, View } from 'react-native';

import { Avatar } from '@/components/avatar';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import type { PlacePerson } from '@/lib/api';

/** A training partner at a place, with why they're a good match. */
export function PersonRow({ person }: { person: PlacePerson }) {
  const isMatch = person.sameLevel && person.sharedDisciplines.length > 0;

  return (
    <View style={styles.row}>
      <Avatar id={person.id} name={person.displayName} />
      <View style={styles.flex}>
        <View style={styles.nameRow}>
          <ThemedText type="smallBold" numberOfLines={1} style={styles.shrink}>
            {person.displayName}
          </ThemedText>
          {isMatch ? (
            <ThemedView style={styles.matchBadge}>
              <ThemedText type="small" style={styles.matchText}>
                Good match
              </ThemedText>
            </ThemedView>
          ) : null}
        </View>
        <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
          {person.level}
          {person.sameLevel ? ' (like you)' : ''} ·{' '}
          {person.disciplines.join(', ') || 'No disciplines yet'}
        </ThemedText>
        <ThemedText type="small" themeColor="textSecondary">
          {person.sessionCount} {person.sessionCount === 1 ? 'session' : 'sessions'} here
          {person.sharedDisciplines.length > 0
            ? ` · You both do ${person.sharedDisciplines.join(', ')}`
            : ''}
        </ThemedText>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  row: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.three,
  },
  flex: {
    flex: 1,
  },
  nameRow: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.two,
  },
  shrink: {
    flexShrink: 1,
  },
  matchBadge: {
    backgroundColor: '#30A46C',
    paddingHorizontal: Spacing.two,
    borderRadius: 999,
  },
  matchText: {
    color: '#ffffff',
  },
});
