import { router, Stack, useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import {
  ActivityIndicator,
  Alert,
  Platform,
  Pressable,
  ScrollView,
  StyleSheet,
  View,
} from 'react-native';

import { Avatar } from '@/components/avatar';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Button } from '@/components/ui/button';
import { MaxContentWidth, Spacing } from '@/constants/theme';
import { useApiQuery } from '@/hooks/use-api-query';
import {
  cancelSession,
  fetchSession,
  joinSession,
  leaveSession,
  type SessionDetail,
} from '@/lib/api';
import { useAuth } from '@/lib/auth';
import { formatDuration, formatLevel, formatSessionTime } from '@/lib/format';

export default function SessionScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const token = useAuth().session?.token ?? '';
  const session = useApiQuery((signal) => fetchSession(token, id, signal), [token, id]);
  const [busy, setBusy] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);

  async function run(action: () => Promise<SessionDetail | void>) {
    setBusy(true);
    setActionError(null);
    try {
      const result = await action();
      if (result) session.setData(result);
      else session.reload();
    } catch (e) {
      setActionError(e instanceof Error ? e.message : 'Something went wrong.');
    } finally {
      setBusy(false);
    }
  }

  function confirmCancel() {
    const doCancel = () => run(() => cancelSession(token, id));
    if (Platform.OS === 'web') {
      if (globalThis.confirm?.('Cancel this session for everyone?')) void doCancel();
      return;
    }
    Alert.alert('Cancel session?', 'Everyone who joined will lose their spot.', [
      { text: 'Keep it', style: 'cancel' },
      { text: 'Cancel session', style: 'destructive', onPress: () => void doCancel() },
    ]);
  }

  const s = session.data;
  if (!s) {
    return (
      <ThemedView style={styles.centered}>
        <Stack.Screen options={{ title: 'Session' }} />
        {session.status === 'error' ? (
          <ThemedText themeColor="textSecondary">{session.error}</ThemedText>
        ) : (
          <ActivityIndicator />
        )}
      </ThemedView>
    );
  }

  const spotsLeft = s.capacity - s.participants.length;

  return (
    <ThemedView style={styles.container}>
      <Stack.Screen options={{ title: s.discipline }} />
      <ScrollView contentContainerStyle={styles.content}>
        <View style={styles.header}>
          <ThemedText type="subtitle">{s.discipline}</ThemedText>
          <ThemedText>{formatSessionTime(s.startsAt)}</ThemedText>
          <Pressable
            onPress={() => router.push({ pathname: '/places/[id]', params: { id: s.placeId } })}
            accessibilityRole="link">
            <ThemedText type="linkPrimary">
              {s.placeName} · {s.placeAddress}
            </ThemedText>
          </Pressable>
        </View>

        {s.isCancelled ? (
          <ThemedView type="backgroundSelected" style={styles.notice}>
            <ThemedText type="smallBold">This session was cancelled.</ThemedText>
          </ThemedView>
        ) : null}

        <ThemedView type="backgroundElement" style={styles.card}>
          <Row label="Duration" value={formatDuration(s.durationMin)} />
          <Row label="Level" value={formatLevel(s.level)} />
          <Row
            label="Spots"
            value={spotsLeft > 0 ? `${spotsLeft} of ${s.capacity} left` : 'Full'}
          />
          <Row label="Organizer" value={s.organizer.displayName} />
        </ThemedView>

        {s.description ? <ThemedText>{s.description}</ThemedText> : null}

        <View style={styles.section}>
          <ThemedText type="smallBold">Going ({s.participants.length})</ThemedText>
          {s.participants.map((p) => (
            <View key={p.id} style={styles.person}>
              <Avatar id={p.id} name={p.displayName} size={36} />
              <View>
                <ThemedText type="small">
                  {p.displayName}
                  {p.id === s.organizer.id ? ' (organizer)' : ''}
                </ThemedText>
                <ThemedText type="small" themeColor="textSecondary">
                  {p.level}
                </ThemedText>
              </View>
            </View>
          ))}
        </View>

        {actionError ? (
          <ThemedText type="small" style={styles.error}>
            {actionError}
          </ThemedText>
        ) : null}

        {!s.isCancelled &&
          (s.isOrganizer ? (
            <Button
              title="Cancel session"
              variant="secondary"
              loading={busy}
              onPress={confirmCancel}
            />
          ) : s.isJoined ? (
            <Button
              title="Leave session"
              variant="secondary"
              loading={busy}
              onPress={() => run(() => leaveSession(token, id))}
            />
          ) : (
            <Button
              title={spotsLeft > 0 ? 'Join session' : 'Session is full'}
              disabled={spotsLeft <= 0}
              loading={busy}
              onPress={() => run(() => joinSession(token, id))}
            />
          ))}
      </ScrollView>
    </ThemedView>
  );
}

function Row({ label, value }: { label: string; value: string }) {
  return (
    <View style={styles.row}>
      <ThemedText type="small" themeColor="textSecondary">
        {label}
      </ThemedText>
      <ThemedText type="small">{value}</ThemedText>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
  },
  centered: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  content: {
    width: '100%',
    maxWidth: MaxContentWidth,
    alignSelf: 'center',
    padding: Spacing.four,
    gap: Spacing.four,
  },
  header: {
    gap: Spacing.one,
  },
  notice: {
    padding: Spacing.three,
    borderRadius: Spacing.three,
  },
  card: {
    padding: Spacing.three,
    borderRadius: Spacing.three,
    gap: Spacing.two,
  },
  row: {
    flexDirection: 'row',
    justifyContent: 'space-between',
  },
  section: {
    gap: Spacing.two,
  },
  person: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.three,
  },
  error: {
    color: '#E5484D',
  },
});
