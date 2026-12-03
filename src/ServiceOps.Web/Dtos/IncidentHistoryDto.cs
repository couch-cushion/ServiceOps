using ServiceOps.Web.Services;
using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record IncidentHistoryDto
    (
        [Required] int HistoryId,
        [Required] int IncidentId,
        IncidentStatus Status,
        [Required] string Remark = "No Remark Added.",
        [Required] DateTime UpdatedAtUtc = default
    );
}
