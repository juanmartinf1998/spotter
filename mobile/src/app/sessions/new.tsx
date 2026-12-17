import { router, Stack, useLocalSearchParams } from 'expo-router';
import { useMemo, useState, type ReactNode } from 'react';
import { Pressable, ScrollView, StyleSheet, View } from 'react-native';

import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Button } from '@/components/ui/button';
import { Chip } from '@/components/ui/chip';
import { TextField } from '@/components/ui/text-field';
import { MaxContentWidth, Spacing } from '@/constants/theme';
import { useApiQuery } from '@/hooks/use-api-query';
import {
  ApiError,
  createSession,
  fetchDisciplines,
  fetchPlace,
  LEVELS,
  type Level,
} from '@/lib/api';
import { useAuth } from '@/lib/auth';

const DAYS_AHEAD = 7;
const TIMES = Array.from({ length: 33 }, (_, i) => 6 * 60 + i * 30); // 06:00 to 22:00, every 30 min
const DURATIONS = [30, 45, 60, 90, 120];
const dayLabel = new Intl.DateTimeFormat('en-US', { weekday: 'short', day: 'numeric' });

export default function NewSessionScreen() {
  const { placeId } = useLocalSearchParams<{ placeId: string }>();
  const { session } = useAuth();
  const token = session?.token ?? '';

  const place = useApiQuery((signal) => fetchPlace(placeId, signal), [placeId]);
  const disciplines = useApiQuery((signal) => fetchDisciplines(signal), []);

  const days = useMemo(() => {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return Array.from({ length: DAYS_AHEAD }, (_, i) => new Date(today.getTime() + i * 86_400_000));
  }, []);

  const [disciplineId, setDisciplineId] = useState<number | null>(
    session?.user.disciplines[0]?.id ?? null,
  );
  const [dayIndex, setDayIndex] = useState(1);
  const [minutes, setMinutes] = useState(19 * 60);
  const [durationMin, setDurationMin] = useState(60);
  const [level, setLevel] = useState<Level | null>(null);
  const [capacity, setCapacity] = useState(6);
  const [description, setDescription] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const startsAt = new Date(days[dayIndex]!.getTime() + minutes * 60_000);
  const isPast = startsAt.getTime() < Date.now() + 5 * 60_000;

  async function onSubmit() {
    if (disciplineId == null) return;
    setError(null);
    setSubmitting(true);
    try {
      const created = await createSession(token, {
        placeId,
        disciplineId,
        startsAt: startsAt.toISOString(),
        durationMin,
        level,
        capacity,
        description: description.trim() || null,
      });
      router.replace({ pathname: '/sessions/[id]', params: { id: created.id } });
    } catch (e) {
      setError(e instanceof ApiError || e instanceof Error ? e.message : 'Something went wrong.');
      setSubmitting(false);
    }
  }

  return (
    <ThemedView style={styles.container}>
      <Stack.Screen options={{ title: 'New session' }} />
      <ScrollView contentContainerStyle={styles.content} keyboardShouldPersistTaps="handled">
        <View>
          <ThemedText type="subtitle">New session</ThemedText>
          <ThemedText type="small" themeColor="textSecondary">
            {place.data ? `At ${place.data.name}` : ' '}
          </ThemedText>
        </View>

        <Field label="What">
          {disciplines.data?.map((d) => (
            <Chip
              key={d.id}
              label={d.name}
              selected={disciplineId === d.id}
              onPress={() => setDisciplineId(d.id)}
            />
          ))}
        </Field>

        <Field label="Day">
          {days.map((day, i) => (
            <Chip
              key={day.toISOString()}
              label={i === 0 ? 'Today' : i === 1 ? 'Tomorrow' : dayLabel.format(day)}
              selected={dayIndex === i}
              onPress={() => setDayIndex(i)}
            />
          ))}
        </Field>

        <View style={styles.field}>
          <ThemedText type="smallBold">Time</ThemedText>
          <ScrollView
            horizontal
            showsHorizontalScrollIndicator={false}
            contentContainerStyle={styles.chips}>
            {TIMES.map((m) => (
              <Chip
                key={m}
                label={formatClock(m)}
                selected={minutes === m}
                onPress={() => setMinutes(m)}
              />
            ))}
          </ScrollView>
          {isPast ? (
            <ThemedText type="small" style={styles.error}>
              That time has already passed. Pick a later one.
            </ThemedText>
          ) : null}
        </View>

        <Field label="Duration">
          {DURATIONS.map((d) => (
            <Chip
              key={d}
              label={d < 60 ? `${d} min` : `${d / 60} h`}
              selected={durationMin === d}
              onPress={() => setDurationMin(d)}
            />
          ))}
        </Field>

        <Field label="Level">
          <Chip label="All levels" selected={level === null} onPress={() => setLevel(null)} />
          {LEVELS.map((l) => (
            <Chip
              key={l.value}
              label={l.label}
              selected={level === l.value}
              onPress={() => setLevel(l.value)}
            />
          ))}
        </Field>

        <View style={styles.field}>
          <ThemedText type="smallBold">Spots (including you)</ThemedText>
          <View style={styles.stepper}>
            <StepButton label="−" onPress={() => setCapacity((c) => Math.max(2, c - 1))} />
            <ThemedText type="subtitle" style={styles.capacity}>
              {capacity}
            </ThemedText>
            <StepButton label="+" onPress={() => setCapacity((c) => Math.min(50, c + 1))} />
          </View>
        </View>

        <TextField
          label="Description (optional)"
          value={description}
          onChangeText={setDescription}
          placeholder="What's the plan? Meeting point?"
          maxLength={500}
          multiline
          style={styles.multiline}
        />

        {error ? (
          <ThemedText type="small" style={styles.error}>
            {error}
          </ThemedText>
        ) : null}

        <Button
          title="Create session"
          onPress={onSubmit}
          loading={submitting}
          disabled={disciplineId == null || isPast}
        />
      </ScrollView>
    </ThemedView>
  );
}

function Field({ label, children }: { label: string; children: ReactNode }) {
  return (
    <View style={styles.field}>
      <ThemedText type="smallBold">{label}</ThemedText>
      <View style={[styles.chips, styles.wrap]}>{children}</View>
    </View>
  );
}

function StepButton({ label, onPress }: { label: string; onPress: () => void }) {
  return (
    <Pressable
      onPress={onPress}
      accessibilityRole="button"
      accessibilityLabel={label === '+' ? 'More spots' : 'Fewer spots'}>
      <ThemedView type="backgroundElement" style={styles.stepButton}>
        <ThemedText type="subtitle">{label}</ThemedText>
      </ThemedView>
    </Pressable>
  );
}

function formatClock(totalMinutes: number): string {
  const h = Math.floor(totalMinutes / 60);
  const m = totalMinutes % 60;
  return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`;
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
  field: {
    gap: Spacing.two,
  },
  chips: {
    flexDirection: 'row',
    gap: Spacing.two,
  },
  wrap: {
    flexWrap: 'wrap',
  },
  stepper: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: Spacing.three,
  },
  stepButton: {
    width: 48,
    height: 48,
    borderRadius: 24,
    alignItems: 'center',
    justifyContent: 'center',
  },
  capacity: {
    minWidth: 48,
    textAlign: 'center',
  },
  multiline: {
    minHeight: 96,
    paddingTop: Spacing.three,
    textAlignVertical: 'top',
  },
  error: {
    color: '#E5484D',
  },
});
