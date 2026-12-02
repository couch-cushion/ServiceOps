using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ServiceOps.Web.Models;
using ServiceOps.Web.Dtos;
using System.Data;

namespace ServiceOps.Web.Services
{
    public class IncidentService
    {
        private readonly List<Incident> _incidents = new();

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

        public UpdateStatusResult UpdateStatus(int incidentId, string requestStatus)
        {
            //find incident.

            Incident? incident = _incidents.FirstOrDefault(i => i.IncidentId == incidentId);

            if(incident == null)
            {
                return new UpdateStatusResult(UpdateStatusOutcome.NotFound);
            }
            if (string.IsNullOrWhiteSpace(requestStatus))
            {
                return new UpdateStatusResult(UpdateStatusOutcome.InvalidStatus);
            }

            string target = requestStatus.Trim();

            bool isKnownStatus =
                target.Equals("Open", StringComparison.OrdinalIgnoreCase)
                || target.Equals("InProgress", StringComparison.OrdinalIgnoreCase)
                || target.Equals("Resolved", StringComparison.OrdinalIgnoreCase);

            if (!isKnownStatus)
            {
                return new UpdateStatusResult(
                    UpdateStatusOutcome.InvalidStatus);
            }

            bool canStart =
                incident.Status == "Open"
                && target.Equals("Inprogress", StringComparison.OrdinalIgnoreCase);

            bool canResolve =
                incident.Status == "InProgress"
                && target.Equals("Resolved", StringComparison.OrdinalIgnoreCase);

            if (canStart)
            {
                incident.Status = "InProgress";
            }

            else if (canResolve)
            {
                incident.Status = "Resolved";
                
            }
            else
            {
                return new UpdateStatusResult(UpdateStatusOutcome.Conflict);
            }
            

            var incidentDto = new IncidentDto(
                    incident.IncidentId,
                    incident.Title,
                    incident.Description,
                    incident.Status,
                    incident.CreatedAtUtc
                );
            return new UpdateStatusResult(UpdateStatusOutcome.Updated, incidentDto);
        }
    }
}
