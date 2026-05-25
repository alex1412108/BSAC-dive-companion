namespace BSAC_dive_companion.Models
{
    public class DiveSite
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Area { get; set; } = string.Empty; //eg north shore, south shore, west end, east end, seamount

        public string Description { get; set; } = string.Empty;

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public int TypicalDepthMinMeters { get; set; }

        public int TypicalDepthMaxMeters { get; set; }

        public string EntryType { get; set; } = string.Empty; //sand, rock, cliff, boat

        public string IdealWindDirections { get; set; } = string.Empty;

        public string AvoidWindDirections { get; set; } = string.Empty;

        public int BaseDifficultyRating { get; set; }
    }
}
