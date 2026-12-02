using System.ComponentModel.DataAnnotations;

namespace ServiceOps.Web.Dtos
{
    public record CreateIncidentDto
    (
        [Required] string Title,
        [Required] string Description
    );
    
}
