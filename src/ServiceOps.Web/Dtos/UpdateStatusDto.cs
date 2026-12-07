using ServiceOps.Web.Services;
using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record UpdateStatusDto(
        [Required] IncidentStatus? Status,
        [Required] [StringLength(200)] string Remark
        );
}
