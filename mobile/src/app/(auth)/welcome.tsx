import { router } from 'expo-router';
import { StyleSheet, View } from 'react-native';

import { AuthScreen } from '@/components/auth-screen';
import { ThemedText } from '@/components/themed-text';
import { Button } from '@/components/ui/button';
import { Spacing } from '@/constants/theme';

export default function WelcomeScreen() {
  return (
    <AuthScreen title="Spotter" subtitle="Find people to train with, at any level.">
      <View style={styles.body}>
        <ThemedText themeColor="textSecondary">
          Discover gyms and outdoor spots near you, join group sessions, or start your own.
        </ThemedText>
      </View>
      <View style={styles.actions}>
        <Button title="Create account" onPress={() => router.push('/register')} />
        <Button title="Log in" variant="secondary" onPress={() => router.push('/login')} />
      </View>
    </AuthScreen>
  );
}

const styles = StyleSheet.create({
  body: {
    flex: 1,
  },
  actions: {
    gap: Spacing.two,
  },
});
