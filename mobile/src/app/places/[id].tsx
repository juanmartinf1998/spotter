import { router, Stack, useLocalSearchParams } from 'expo-router';
import type { ReactNode } from 'react';
import { ActivityIndicator, ScrollView, StyleSheet, View } from 'react-native';

import { Avatar } from '@/components/avatar';
import { PersonRow } from '@/components/person-row';
import { SessionCard } from '@/components/session-card';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Button } from '@/components/ui/button';
import { MaxContentWidth, Spacing } from '@/constants/theme';
import { useApiQuery } from '@/hooks/use-api-query';
import { fetchPlace, fetchPlacePeople, fetchPlaceSessions } from '@/lib/api';
import { useAuth } from '@/lib/auth';

const KIND_LABEL = { Gym: 'Gym', PublicSpace: 'Public space' } as const;

export default function PlaceScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const token = useAuth().session?.token ?? '';

  const place = useApiQuery((signal) => fetchPlace(id, signal), [id]);
  const sessions = useApiQuery((signal) => fetchPlaceSessions(token, id, signal), [token, id]);
  const people = useApiQuery((signal) => fetchPlacePeople(token, id, signal), [token, id]);

  return (
    <ThemedView style={styles.container}>
      <Stack.Screen options={{ title: place.data?.name ?? 'Place' }} />
      <ScrollView contentContainerStyle={styles.content}>
        {place.data ? (
          <View style={styles.header}>
            <ThemedText type="subtitle">{place.data.name}</ThemedText>
            <ThemedText type="small" themeColor="textSecondary">
              {KIND_LABEL[place.data.kind]} · {place.data.address}
            </ThemedText>
          </View>
        ) : place.status === 'error' ? (
          <ThemedText themeColor="textSecondary">{place.error}</ThemedText>
        ) : (
          <ActivityIndicator />
        )}

        <Button
          title="Create a session here"
          onPress={() => router.push({ pathname: '/sessions/new', params: { placeId: id } })}
        />

        <Section title="Upcoming sessions">
          {sessions.data?.length ? (
            sessions.data.map((s) => <SessionCard key={s.id} session={s} />)
          ) : (
            <Empty
              loading={sessions.status === 'loading'}
              text="No sessions yet. Start the first one!"
            />
          )}
        </Section>

        <Section
          title="People who train here"
          subtitle="From sessions in the last 60 days. Best matches for you first.">
          {people.data?.length ? (
            <>
              <View style={styles.avatarStack}>
                {people.data.slice(0, 6).map((p, i) => (
                  <View key={p.id} style={{ marginLeft: i === 0 ? 0 : -10 }}>
                    <Avatar id={p.id} name={p.displayName} size={36} />
                  </View>
                ))}
                <ThemedText type="small" themeColor="textSecondary" style={styles.avatarCaption}>
                  {people.data.length} {people.data.length === 1 ? 'person' : 'people'}
                </ThemedText>
              </View>
              <ThemedView type="backgroundElement" style={styles.peopleCard}>
                {people.data.map((p) => (
                  <PersonRow key={p.id} person={p} />
                ))}
              </ThemedView>
            </>
          ) : (
            <Empty loading={people.status === 'loading'} text="Nobody has trained here yet." />
          )}
        </Section>
      </ScrollView>
    </ThemedView>
  );
}

function Section({
  title,
  subtitle,
  children,
}: {
  title: string;
  subtitle?: string;
  children: ReactNode;
}) {
  return (
    <View style={styles.section}>
      <View>
        <ThemedText type="smallBold">{title}</ThemedText>
        {subtitle ? (
          <ThemedText type="small" themeColor="textSecondary">
            {subtitle}
          </ThemedText>
        ) : null}
      </View>
      {children}
    </View>
  );
}

function Empty({ loading, text }: { loading: boolean; text: string }) {
  return loading ? (
    <ActivityIndicator />
  ) : (
    <ThemedText type="small" themeColor="textSecondary">
      {text}
    </ThemedText>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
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
  section: {
    gap: Spacing.two,
  },
  avatarStack: {
    flexDirection: 'row',
    alignItems: 'center',
  },
  avatarCaption: {
    marginLeft: Spacing.two,
  },
  peopleCard: {
    padding: Spacing.three,
    borderRadius: Spacing.three,
    gap: Spacing.three,
  },
});
