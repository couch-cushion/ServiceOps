using ServiceOps.Web.Services;

namespace ServiceOps.Web.Models
{
    public class Incident
    {
        public int IncidentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IncidentStatus Status { get; set; } = IncidentStatus.Open;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
    }
}
