import type { Coords } from '@/hooks/use-current-location';
import type { Place } from '@/lib/api';

type Props = {
  center: Coords;
  places: Place[];
  showsUserLocation: boolean;
  focusedPlaceId?: string | null;
  onSelectPlace?: (place: Place) => void;
};

/** react-native-maps has no web support, so web shows the list only. */
export function PlacesMap(_props: Props) {
  return null;
}

export const isMapSupported = false;
