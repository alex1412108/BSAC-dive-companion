export type DiveConditionRequest = {
  windDirection: string;
  windSpeedKnots: number;
  currentDirection: string;
  currentSpeedKnots: number;
  tideState: string;
  airTemperatureC: number;
  waterTemperatureC: number;
};

export type DiveSiteSuggestion = {
  diveSiteId: number;
  name: string;
  suitabilityScore: number;
  difficultyRating: number;
  summary: string;
  warnings: string[];
};