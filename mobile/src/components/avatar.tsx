import { StyleSheet, View } from 'react-native';

import { ThemedText } from '@/components/themed-text';
import { useTheme } from '@/hooks/use-theme';
import { initials } from '@/lib/format';

const PALETTE = [
  '#3E63DD',
  '#30A46C',
  '#E5484D',
  '#F76B15',
  '#8E4EC6',
  '#0090FF',
  '#D6409F',
  '#12A594',
];

/** Initials on a color picked from the person's id, so it stays the same everywhere. */
export function Avatar({ id, name, size = 40 }: { id: string; name: string; size?: number }) {
  const theme = useTheme();
  const color = PALETTE[hash(id) % PALETTE.length];

  return (
    <View
      style={[
        styles.avatar,
        {
          width: size,
          height: size,
          borderRadius: size / 2,
          backgroundColor: color,
          borderColor: theme.background,
        },
      ]}
      accessibilityLabel={name}>
      <ThemedText style={[styles.text, { fontSize: size * 0.38, lineHeight: size * 0.5 }]}>
        {initials(name)}
      </ThemedText>
    </View>
  );
}

function hash(value: string): number {
  let h = 0;
  for (let i = 0; i < value.length; i++) h = (h * 31 + value.charCodeAt(i)) | 0;
  return Math.abs(h);
}

const styles = StyleSheet.create({
  avatar: {
    alignItems: 'center',
    justifyContent: 'center',
    borderWidth: 2,
  },
  text: {
    color: '#ffffff',
    fontWeight: 700,
  },
});
