using BSAC_dive_companion.Models;
using BSAC_dive_companion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BSAC_dive_companion.Controllers
{
    // API controller exposing dive site data endpoints.
    // Used by the client to retrieve lists of dive sites and details for one site.
    [ApiController]
    [Route("api/[controller]")]
    public class DiveSitesController : ControllerBase
    {
        // Service responsible for retrieving dive site data.
        private readonly DiveSiteService _diveSiteService;

        public DiveSitesController(DiveSiteService diveSiteService)
        {
            // Dependency injection provides the service instance.
            _diveSiteService = diveSiteService;
        }

        // GET api/DiveSites
        // Returns all available dive sites.
        [HttpGet]
        public ActionResult<IEnumerable<DiveSite>> GetDiveSites()
        {
            return Ok(_diveSiteService.GetAll());
        }

        // GET api/DiveSites/{id}
        // Returns a single dive site by id, or 404 if not found.
        [HttpGet("{id:int}")]
        public ActionResult<DiveSite> GetDiveSiteById(int id)
        {
            var diveSite = _diveSiteService.GetById(id);

            if (diveSite is null)
            {
                return NotFound();
            }

            return Ok(diveSite);
        }
    }
}