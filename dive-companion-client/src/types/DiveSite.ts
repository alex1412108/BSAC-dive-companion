export type DiveSite = {
  id: number;
  name: string;
  area: string;
  description: string;
  latitude: number;
  longitude: number;
  typicalDepthMinMeters: number;
  typicalDepthMaxMeters: number;
  entryType: string;
  idealWindDirections: string;
  avoidWindDirections: string;
  baseDifficultyRating: number;
};