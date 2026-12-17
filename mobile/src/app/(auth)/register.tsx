import { router } from 'expo-router';
import { useEffect, useState } from 'react';
import { Pressable, StyleSheet, View } from 'react-native';

import { AuthScreen } from '@/components/auth-screen';
import { ThemedText } from '@/components/themed-text';
import { Button } from '@/components/ui/button';
import { Chip } from '@/components/ui/chip';
import { TextField } from '@/components/ui/text-field';
import { Spacing } from '@/constants/theme';
import { ApiError, fetchDisciplines, LEVELS, type Discipline, type Level } from '@/lib/api';
import { useAuth } from '@/lib/auth';

export default function RegisterScreen() {
  const { signUp } = useAuth();
  const [displayName, setDisplayName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [level, setLevel] = useState<Level>('Beginner');
  const [disciplines, setDisciplines] = useState<Discipline[]>([]);
  const [selected, setSelected] = useState<number[]>([]);
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    const controller = new AbortController();
    fetchDisciplines(controller.signal)
      .then(setDisciplines)
      .catch(() => {
        // Disciplines are optional at sign-up; the list just stays empty.
      });
    return () => controller.abort();
  }, []);

  function toggleDiscipline(id: number) {
    setSelected((current) =>
      current.includes(id) ? current.filter((d) => d !== id) : [...current, id],
    );
  }

  async function onSubmit() {
    setError(null);
    setFieldErrors({});
    setSubmitting(true);
    try {
      await signUp({ email, password, displayName, level, disciplineIds: selected });
    } catch (e) {
      if (e instanceof ApiError && Object.keys(e.fieldErrors).length > 0) {
        setFieldErrors(e.fieldErrors);
      } else {
        setError(e instanceof Error ? e.message : 'Something went wrong.');
      }
      setSubmitting(false);
    }
  }

  return (
    <AuthScreen title="Create your account" subtitle="It takes less than a minute.">
      <View style={styles.form}>
        <TextField
          label="Name"
          value={displayName}
          onChangeText={setDisplayName}
          autoComplete="name"
          textContentType="name"
          error={fieldErrors.displayName?.[0]}
        />
        <TextField
          label="Email"
          value={email}
          onChangeText={setEmail}
          autoCapitalize="none"
          autoComplete="email"
          keyboardType="email-address"
          textContentType="emailAddress"
          placeholder="you@example.com"
          error={fieldErrors.email?.[0]}
        />
        <TextField
          label="Password"
          value={password}
          onChangeText={setPassword}
          secureTextEntry
          autoComplete="new-password"
          textContentType="newPassword"
          placeholder="At least 8 characters"
          error={fieldErrors.password?.[0]}
        />

        <View style={styles.group}>
          <ThemedText type="smallBold">Your level</ThemedText>
          <View style={styles.chips}>
            {LEVELS.map((option) => (
              <Chip
                key={option.value}
                label={option.label}
                selected={level === option.value}
                onPress={() => setLevel(option.value)}
              />
            ))}
          </View>
        </View>

        {disciplines.length > 0 && (
          <View style={styles.group}>
            <ThemedText type="smallBold">What do you train?</ThemedText>
            <View style={styles.chips}>
              {disciplines.map((d) => (
                <Chip
                  key={d.id}
                  label={d.name}
                  selected={selected.includes(d.id)}
                  onPress={() => toggleDiscipline(d.id)}
                />
              ))}
            </View>
          </View>
        )}

        {error ? (
          <ThemedText type="small" style={styles.error}>
            {error}
          </ThemedText>
        ) : null}
      </View>

      <View style={styles.actions}>
        <Button
          title="Create account"
          onPress={onSubmit}
          loading={submitting}
          disabled={!displayName || !email || !password}
        />
        <Pressable onPress={() => router.replace('/login')} accessibilityRole="link">
          <ThemedText type="linkPrimary" style={styles.center}>
            Already have an account? Log in
          </ThemedText>
        </Pressable>
      </View>
    </AuthScreen>
  );
}

const styles = StyleSheet.create({
  form: {
    gap: Spacing.three,
  },
  group: {
    gap: Spacing.two,
  },
  chips: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: Spacing.two,
  },
  actions: {
    gap: Spacing.two,
  },
  error: {
    color: '#E5484D',
  },
  center: {
    textAlign: 'center',
  },
});
