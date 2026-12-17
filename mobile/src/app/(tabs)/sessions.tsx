import { ActivityIndicator, FlatList, Platform, StyleSheet, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { SessionCard } from '@/components/session-card';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { BottomTabInset, MaxContentWidth, Spacing } from '@/constants/theme';
import { useApiQuery } from '@/hooks/use-api-query';
import { fetchMySessions } from '@/lib/api';
import { useAuth } from '@/lib/auth';

export default function MySessionsScreen() {
  const token = useAuth().session?.token ?? '';
  const sessions = useApiQuery((signal) => fetchMySessions(token, signal), [token]);

  return (
    <ThemedView style={styles.container}>
      <SafeAreaView style={styles.safeArea} edges={['top', 'left', 'right']}>
        <View style={styles.header}>
          <ThemedText type="subtitle">My sessions</ThemedText>
          <ThemedText type="small" themeColor="textSecondary">
            Sessions you joined or organize
          </ThemedText>
        </View>

        {sessions.data ? (
          <FlatList
            data={sessions.data}
            keyExtractor={(s) => s.id}
            renderItem={({ item }) => <SessionCard session={item} showPlace />}
            contentContainerStyle={styles.list}
            ListEmptyComponent={
              <ThemedText type="small" themeColor="textSecondary">
                Nothing planned yet. Find a place in Explore and join a session.
              </ThemedText>
            }
          />
        ) : sessions.status === 'error' ? (
          <ThemedText type="small" themeColor="textSecondary">
            {sessions.error}
          </ThemedText>
        ) : (
          <ActivityIndicator />
        )}
      </SafeAreaView>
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
  list: {
    gap: Spacing.two,
    paddingBottom: BottomTabInset + Spacing.four,
  },
});
