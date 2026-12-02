using Microsoft.AspNetCore.Mvc;
using ServiceOps.Web.Dtos;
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
        public ActionResult<List<IncidentDto>> GetAll()
        {
            var incidentList = _incidentService.GetAllIncidents();

            return Ok(incidentList);
        }

        
        [HttpGet("{id:int}")]
        public ActionResult<IncidentDto> GetById(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Incident ID must be greater than zero.");
            }

            var incident = _incidentService.GetIncidentById(id);

            if(incident == null)
            {
                return NotFound("Incident doesnt exist.");
            }

            return Ok(incident);
        }

        [HttpPost]
        public ActionResult<IncidentDto> CreateIncident([FromBody] CreateIncidentDto createIncident)
        {
            if(string.IsNullOrWhiteSpace(createIncident.Title)||
                (string.IsNullOrWhiteSpace(createIncident.Description)))
            {
                return BadRequest("Title and Description cannot be empty.");
            }

            var incident = _incidentService.CreateIncident(createIncident);

            if(incident == null)
            {
                return BadRequest("Incident could not be created.");
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = incident.IncidentId },
                incident
            );
        }
    }
}
