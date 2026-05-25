using BSAC_dive_companion.Models;
using BSAC_dive_companion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BSAC_dive_companion.Controllers
{
    // API controller for dive planning operations.
    // Exposes endpoints used by the client to request suitable dive sites.
    [ApiController]
    [Route("api/[controller]")]
    public class DivePlannerController : ControllerBase
    {
        // Service that ranks dive sites based on the provided conditions.
        private readonly DiveSuitabilityService _suitabilityService;

        // Service for retrieving dive site data from storage or configuration.
        private readonly DiveSiteService _diveSiteService;


        public DivePlannerController(
            DiveSuitabilityService suitabilityService,
            DiveSiteService diveSiteService)
        {
            // Use dependency injection to get required services.
            _suitabilityService = suitabilityService;
            _diveSiteService = diveSiteService;
        }

        [HttpPost("suggest")]
        public ActionResult<List<DiveSiteSuggestion>> SuggestDiveSites(DiveConditionRequest conditions)
        {
            // Load all available dive sites before scoring them.
            var diveSites = _diveSiteService.GetAll();

            // Generate ranked suggestions for the current conditions.
            var suggestions = _suitabilityService.SuggestDiveSites(diveSites, conditions);

            // Return the suggestion list with HTTP 200 OK.
            return Ok(suggestions);
        }
    }
}