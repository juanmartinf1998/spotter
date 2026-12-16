import type { ConfigContext, ExpoConfig } from 'expo/config';

/**
 * Extends app.json with values that must not be committed.
 * Put GOOGLE_MAPS_API_KEY in mobile/.env.local (git-ignored); Expo loads it automatically.
 */
export default ({ config }: ConfigContext): ExpoConfig => {
  const googleMapsApiKey = process.env.GOOGLE_MAPS_API_KEY;

  return {
    ...config,
    name: config.name ?? 'Spotter',
    slug: config.slug ?? 'spotter',
    plugins: [
      ...(config.plugins ?? []),
      [
        'react-native-maps',
        {
          androidGoogleMapsApiKey: googleMapsApiKey,
          iosGoogleMapsApiKey: googleMapsApiKey,
        },
      ],
    ],
    extra: {
      ...config.extra,
      hasGoogleMapsKey: Boolean(googleMapsApiKey),
    },
  };
};
