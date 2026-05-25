namespace BSAC_dive_companion.Models
{
    public class DiveHazard
    {
        public int Id { get; set; }

        public int DiveSiteId { get; set; }

        public string HazardName { get; set; } = string.Empty; //eg strong currents, boat traffic, fishing line, 

        public string RiskDescription { get; set; } = string.Empty;

        public string PreventativeMeasures { get; set; } = string.Empty;

        public int Severity { get; set; }
    }
}
