namespace BSAC_dive_companion.Models
{
    public class DiveSiteSuggestion
    {
        public int DiveSiteId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int SuitabilityScore { get; set; }

        public int DifficultyRating { get; set; }

        public string Summary { get; set; } = string.Empty;

        public List<string> Warnings { get; set; } = [];
    }
}
