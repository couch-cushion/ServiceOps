using ServiceOps.Web.Services;
using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record UpdateStatusDto(
        [Required] IncidentStatus? Status,
        [Required] string Remark
        );
}
