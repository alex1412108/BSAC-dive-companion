namespace BSAC_dive_companion.Models
{
    public class DiveConditionRequest
    {
        public string WindDirection { get; set; } = string.Empty;

        public decimal WindSpeedKnots { get; set; }

        public string CurrentDirection { get; set; } = string.Empty;

        public decimal CurrentSpeedKnots { get; set; }

        public string TideState { get; set; } = string.Empty;

        public decimal AirTemperatureC { get; set; }

        public decimal WaterTemperatureC { get; set; }
    }
}
