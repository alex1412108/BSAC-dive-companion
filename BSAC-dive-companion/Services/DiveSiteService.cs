using BSAC_dive_companion.Models;

namespace BSAC_dive_companion.Services
{
    public class DiveSiteService
    {
        private readonly List<DiveSite> _diveSites =
        [
            //template hardcoded data - this will be replaced by a database in the future
            new DiveSite
            {
                Id = 1,
                Name = "North Rock",
                Area = "North Shore",
                Description = "Offshore reef dive with exposure to northerly conditions.",
                Latitude = 32.476m,
                Longitude = -64.765m,
                TypicalDepthMinMeters = 10,
                TypicalDepthMaxMeters = 22,
                EntryType = "Boat",
                IdealWindDirections = "S,SE,SW",
                AvoidWindDirections = "N,NE,NW",
                BaseDifficultyRating = 4
            },
            new DiveSite
            {
                Id = 2,
                Name = "Shelly Bay",
                Area = "North Shore",
                Description = "Shallow sheltered training-friendly site.",
                Latitude = 32.330m,
                Longitude = -64.735m,
                TypicalDepthMinMeters = 2,
                TypicalDepthMaxMeters = 8,
                EntryType = "Shore",
                IdealWindDirections = "S,SE,SW,W",
                AvoidWindDirections = "N,NE",
                BaseDifficultyRating = 1
            },
            new DiveSite
            {
                Id = 3,
                Name = "South Shore Reef",
                Area = "South Shore",
                Description = "Reef dive exposed to southerly swell.",
                Latitude = 32.250m,
                Longitude = -64.800m,
                TypicalDepthMinMeters = 8,
                TypicalDepthMaxMeters = 18,
                EntryType = "Boat",
                IdealWindDirections = "N,NE,NW",
                AvoidWindDirections = "S,SE,SW",
                BaseDifficultyRating = 3
            }
        ];

        public List<DiveSite> GetAll()
        {
            return _diveSites;
        }

        public DiveSite? GetById(int id)
        {
            return _diveSites.FirstOrDefault(site => site.Id == id);
        }
    }
}