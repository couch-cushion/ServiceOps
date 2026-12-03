using ServiceOps.Web.Services;
using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record IncidentDto(
        [Required] int IncidentId,
        [Required] string Title,
        [Required] string Description,
        IncidentStatus Status = IncidentStatus.Open,
        DateTime CreatedAtUtc = default
    );
}
