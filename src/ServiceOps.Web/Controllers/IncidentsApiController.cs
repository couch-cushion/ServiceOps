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
            if (id <= 0)
            {
                return BadRequest("Incident ID must be greater than zero.");
            }

            var incident = _incidentService.GetIncidentById(id);

            if (incident == null)
            {
                return NotFound("Incident doesnt exist.");
            }

            return Ok(incident);
        }

        [HttpPost]
        public ActionResult<IncidentDto> CreateIncident([FromBody] CreateIncidentDto createIncident)
        {
            if (string.IsNullOrWhiteSpace(createIncident.Title) ||
                (string.IsNullOrWhiteSpace(createIncident.Description)))
            {
                return BadRequest("Title and Description cannot be empty.");
            }

            var incident = _incidentService.CreateIncident(createIncident);

            if (incident == null)
            {
                return BadRequest("Incident could not be created.");
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = incident.IncidentId },
                incident
            );
        }

        [HttpPatch("{id:int}/status")]
        public ActionResult<IncidentDto> UpdateStatus(int id, [FromBody] UpdateStatusDto toUpdateStatus)
        {
            if(id <= 0)
            {
                return BadRequest("Id must be greater than zero");
            }

            if(toUpdateStatus.Status is not IncidentStatus requestedStatus)
            {
                return BadRequest("Status is required.");
            }

            var updateInfo = _incidentService.UpdateStatus(id, requestedStatus,toUpdateStatus.Remark);

            switch (updateInfo.Outcome)
            {
                case UpdateStatusOutcome.NotFound:
                    return NotFound();
                case UpdateStatusOutcome.InvalidStatus:
                    return BadRequest("Invalid Status");
                case UpdateStatusOutcome.Conflict:
                    return Conflict("Transition is not permitted.");
                case UpdateStatusOutcome.Updated:
                    return Ok(updateInfo.Incident);
                case UpdateStatusOutcome.InvalidRemark:
                    return BadRequest("A progress remark is required.");
                default:
                    return StatusCode(500);

            }
        }

        [HttpGet("incidenthistory/{id:int?}")]
        public ActionResult<List<IncidentHistoryDto>> GetIncidentHistory(int? id)
        {
            if (id.HasValue)
            {
                if (id.Value <= 0)
                {
                    return BadRequest("Invalid incident ID.");
                }

                if (_incidentService.GetIncidentById(id.Value) == null)
                {
                    return NotFound($"Incident {id.Value} not found.");
                }
            }

            return Ok(_incidentService.GetIncidentHistory(id));
        }
    }
}
