using ServiceOps.Web.Dtos;

namespace ServiceOps.Web.Services
{
    public enum UpdateStatusOutcome
    {
        Updated,
        NotFound,
        InvalidStatus,
        Conflict
    }

    public record UpdateStatusResult(
        UpdateStatusOutcome Outcome,
        IncidentDto? Incident = null
    );
}
