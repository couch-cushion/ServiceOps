using ServiceOps.Web.Models;
using ServiceOps.Web.Dtos;
using System.Data;

namespace ServiceOps.Web.Services
{
    public class IncidentService
    {
        private readonly List<Incident> _incidents = new();
        private readonly List<IncidentHistory> _incidentHistories = new();

        public IncidentDto? CreateIncident(CreateIncidentDto incident)
        {
            // I am not using dtos yet.. let me know when u want me to do it so i  have to all these uh:(!!
            if (string.IsNullOrWhiteSpace(incident.Title)
                || string.IsNullOrWhiteSpace(incident.Description))
            {
                Console.WriteLine("Empty fields cannot be registered.");
                return default;
            }
                

            var cleanedTitle = incident.Title.Trim();
            var cleanedDescription = incident.Description.Trim();

            int idIndex = _incidents.Count ==
                0 ? 1
                : _incidents.Max(i => i.IncidentId) + 1;

            Incident newIncident = new()
            {
                IncidentId = idIndex,
                Title = cleanedTitle,
                Description = cleanedDescription
            };

            _incidents.Add(newIncident);
            IncidentDto response = new(
                newIncident.IncidentId,
                newIncident.Title,
                newIncident.Description,
                newIncident.Status,
                newIncident.CreatedAtUtc
            );

            //Now add history: 
            AddIncidentHistory(
                newIncident.IncidentId,
                newIncident.Status,
                "Incident created."
            );

            return response;
        }

        public List<IncidentDto> GetAllIncidents()
        {
            List<IncidentDto> incidents = _incidents
                .Select(i => new IncidentDto(
                    i.IncidentId,
                    i.Title,
                    i.Description,
                    i.Status,
                    i.CreatedAtUtc
                )).ToList();

            return incidents;
        }

        public IncidentDto? GetIncidentById(int id)
        {
            if(id <= 0)
            {
                return default;
            }
            Incident? incident = _incidents.FirstOrDefault(i => i.IncidentId == id);

            if(incident == null)
            {
                return default;
            }

            IncidentDto incidentDto = new(
                
                incident.IncidentId,
                incident.Title,
                incident.Description,
                incident.Status,
                incident.CreatedAtUtc
            );

            return incidentDto;
            
        }

        public UpdateStatusResult UpdateStatus(int incidentId, IncidentStatus requestStatus, string remark)
        {
            //find incident.

            Incident? incident = _incidents.FirstOrDefault(i => i.IncidentId == incidentId);

            if(incident == null)
            {
                return new UpdateStatusResult(UpdateStatusOutcome.NotFound);
            }

            if (!Enum.IsDefined(requestStatus))
            {
                return new UpdateStatusResult(
                    UpdateStatusOutcome.InvalidStatus);
            }
            if (string.IsNullOrWhiteSpace(remark))
            {
                return new UpdateStatusResult(
                    UpdateStatusOutcome.InvalidRemark);
            }

            remark = remark.Trim();

            bool canStart =
                incident.Status == IncidentStatus.Open
                && requestStatus == IncidentStatus.InProgress;

            bool canUpdateInProgress = 
                incident.Status == IncidentStatus.InProgress
                && requestStatus == IncidentStatus.InProgress;

            bool canResolve =
                incident.Status == IncidentStatus.InProgress
                && requestStatus == IncidentStatus.Resolved;

            if (!(canStart || canUpdateInProgress || canResolve))
            {
                return new UpdateStatusResult(
                    UpdateStatusOutcome.Conflict
                );
            }

            incident.Status = requestStatus;


            var incidentDto = new IncidentDto(
                    incident.IncidentId,
                    incident.Title,
                    incident.Description,
                    incident.Status,
                    incident.CreatedAtUtc
                );

            // Add history: I wanted to create like a log but as a detail record and this is the only way i know..
            AddIncidentHistory(
                incident.IncidentId,
                incident.Status,
                remark
            );
            return new UpdateStatusResult(UpdateStatusOutcome.Updated, incidentDto);
        }

        public List<IncidentHistoryDto>? GetIncidentHistory(int? id)
        {
            var history = _incidentHistories
                .Where(i => id == null || i.IncidentId == id)
                .OrderBy(i => i.UpdatedAtUtc)
                .ThenBy(i => i.IncidentHistoryId)
                .Select(i => new IncidentHistoryDto(
                    i.IncidentHistoryId,
                    i.IncidentId,
                    i.Status,
                    i.Remark,
                    i.UpdatedAtUtc
                    )).ToList();

            if (id != null && history.Count == 0)
            {
                return null;
            }

            return history;
        }

        //Helper Method:
        private void AddIncidentHistory(
            int incidentId,
            IncidentStatus status,
            string remark)
        {
            int historyId = _incidentHistories.Count == 0 ? 1 :
                 _incidentHistories.Max(i => i.IncidentHistoryId) + 1;

            _incidentHistories.Add(new IncidentHistory
            {
                IncidentHistoryId = historyId,
                IncidentId = incidentId,
                Status = status,
                Remark = remark
            });
        }
    }
}
