using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record UpdateStatusDto(
        [Required] string Status
        );
}
