using BSAC_dive_companion.Models;

namespace BSAC_dive_companion.Services
{
    public class DiveSuitabilityService
    {
        // Main entry point for dive site suggestion scoring.
        // Returns a ranked list of suggestions for the requested conditions.
        // Current evaluation criteria is a basic template for future work
        public List<DiveSiteSuggestion> SuggestDiveSites(
            List<DiveSite> diveSites,
            DiveConditionRequest conditions)
        {
            return diveSites
                .Select(site => ScoreSite(site, conditions))
                .OrderByDescending(suggestion => suggestion.SuitabilityScore)
                .ToList();
        }

        // Calculate a suitability score and warning list for a single site.
        private DiveSiteSuggestion ScoreSite(DiveSite site, DiveConditionRequest conditions)
        {
            // Start from a neutral score and adjust based on conditions.
            var score = 100;
            var warnings = new List<string>();

            // Penalise if the wind is coming from an avoided direction.
            if (DirectionListContains(site.AvoidWindDirections, conditions.WindDirection))
            {
                if (conditions.WindSpeedKnots >= 18)
                {
                    score -= 40;
                    warnings.Add("Strong wind from an exposed direction.");
                }
                else if (conditions.WindSpeedKnots >= 10)
                {
                    score -= 25;
                    warnings.Add("Moderate wind from an exposed direction.");
                }
                else
                {
                    score -= 10;
                    warnings.Add("Light wind from a less favourable direction.");
                }
            }

            // Reward sites when the current wind direction is ideal.
            if (DirectionListContains(site.IdealWindDirections, conditions.WindDirection))
            {
                score += 10;
                warnings.Add("Ideal wind direction.");
            }

            // Adjust score for current strength.
            if (conditions.CurrentSpeedKnots >= 1.5m)
            {
                score -= 40;
                warnings.Add("Strong current expected.");
            }
            else if (conditions.CurrentSpeedKnots >= 1.0m)
            {
                score -= 25;
                warnings.Add("Moderate current expected.");
            }
            else if (conditions.CurrentSpeedKnots >= 0.5m)
            {
                score -= 10;
                warnings.Add("Some current expected.");
            }

            // Reduce score based on the site's base difficulty.
            score -= site.BaseDifficultyRating * 5;

            // Ensure the score stays within a 0 to 100 range.
            score = Math.Clamp(score, 0, 100);

            return new DiveSiteSuggestion
            {
                DiveSiteId = site.Id,
                Name = site.Name,
                SuitabilityScore = score,
                DifficultyRating = site.BaseDifficultyRating,
                Summary = BuildSummary(site, conditions, score),
                Warnings = warnings
            };
        }

        // Check whether the provided direction appears in a comma-separated list.
        private static bool DirectionListContains(string directionList, string direction)
        {
            return directionList
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Any(d => string.Equals(d, direction, StringComparison.OrdinalIgnoreCase));
        }

        // Build a short summary message for the suggestion.
        private static string BuildSummary(DiveSite site, DiveConditionRequest conditions, int score)
        {
            if (score >= 80)
            {
                return $"{site.Name} looks favourable based on the provided conditions.";
            }

            if (score >= 60)
            {
                return $"{site.Name} may be suitable, but conditions should be reviewed carefully.";
            }

            return $"{site.Name} may be challenging or unsuitable under the provided conditions.";
        }
    }
}