using ServiceOps.Web.Services;

namespace ServiceOps.Web.Models
{
    public class IncidentHistory
    {
        public int IncidentHistoryId { get; set; }
        public int IncidentId { get; set; }
        public IncidentStatus Status { get; set; }
        public string Remark { get; set; } = string.Empty;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
