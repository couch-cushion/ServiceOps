using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record IncidentDto(
        [Required] int IncidentId,
        [Required] string Title,
        [Required] string Description,
        string Status = "Open",
        DateTime CreatedAtUtc = default
    );
}
