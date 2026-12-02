using Microsoft.AspNetCore.Mvc;
using ServiceOps.Web.Services;

namespace ServiceOps.Web.Controllers
{
    [ApiController]
    [Route("api/incidents")]
    public class IncidentsApiController : ControllerBase
    {
        private readonly IncidentService _incidentService;

        public IncidentsApiController(IncidentService incident)
        {
            _incidentService = incident;
        }
        [HttpGet]
        public IActionResult Incidents()
        {
            var incidentList = _incidentService.GetAllIncidents();

            return Ok(incidentList);
        }

        
        [HttpGet("{id:int}")]
        public IActionResult Incidents(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Id must be greater natural number");
            }

            var incident = _incidentService.GetIncidentById(id);

            if(incident == null)
            {
                return NotFound("Incident doesnt exist.");
            }

            return Ok(incident);

        }
    }
}
