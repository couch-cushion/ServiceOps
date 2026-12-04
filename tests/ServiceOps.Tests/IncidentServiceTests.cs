using ServiceOps.Web.Dtos;
using ServiceOps.Web.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceOps.Tests
{
    /// <summary>
    /// Arrange Act Assert
    /// </summary>
    public class IncidentServiceTests
    {
        [Fact]
        public void OpenIncident_CannotTransitionDirectlyToResolved()
        {
            //Arrange
            var service = new IncidentService();
            var createdIncident = service.CreateIncident(
                new CreateIncidentDto(
                    "Printer offline",
                "Cannot print documents")    
            );
            Assert.NotNull(createdIncident);

            //Act
            var updatedIncident = service.UpdateStatus(
                createdIncident.IncidentId, 
                IncidentStatus.Resolved, 
                "Printer is fixed"
            );

            //Assert

            Assert.Equal(UpdateStatusOutcome.Conflict,
                updatedIncident.Outcome);

            Assert.Null(updatedIncident.Incident);

            var storedIncident = service.GetIncidentById(createdIncident.IncidentId);

            Assert.NotNull(storedIncident);

            Assert.Equal(IncidentStatus.Open, storedIncident.Status);

            var storedHistory = service
                .GetIncidentHistory(createdIncident.IncidentId);

            Assert.Single(storedHistory);
        }

        [Fact]
        public void OpenIncident_CanTransitionToInProgress()
        {
            //Arrange
            var service = new IncidentService();

            var createdIncident = service.CreateIncident(new CreateIncidentDto(
                "Office Wi-Fi disconnected",
                "Staff cannot connect to office Wi-Fi"
            ));

            Assert.NotNull(createdIncident);
            var history = service.GetIncidentHistory(createdIncident.IncidentId);
            var initialHistoryCount = history.Count;
            
            var initialTotalIncidentCount = service.GetAllIncidents().Count;
            var initialHistoryEntry = Assert.Single(history);

            Assert.Equal(IncidentStatus.Open, initialHistoryEntry.Status);

            //Act
            var updatedIncident = service.UpdateStatus(createdIncident.IncidentId, IncidentStatus.InProgress,
                "Technician started investigating the router.");

            //Assert
            Assert.Equal(UpdateStatusOutcome.Updated, updatedIncident.Outcome);
            var historyByid = service.GetIncidentHistory(createdIncident.IncidentId);
            var updatedHistoryCount = historyByid.Count;
            var updatedHistoryById = historyByid.LastOrDefault();
            Assert.NotNull(updatedHistoryById);
            Assert.Equal(initialHistoryCount + 1, updatedHistoryCount);

            var getIncident = service.GetIncidentById(createdIncident.IncidentId);
            Assert.NotNull(getIncident);
            Assert.Equal(IncidentStatus.InProgress, getIncident.Status);
            Assert.NotNull(updatedIncident.Incident);
            Assert.Equal(updatedIncident.Incident, getIncident);
            Assert.Equal(
                IncidentStatus.InProgress,
                updatedHistoryById.Status
            );
            Assert.Equal(
                "Technician started investigating the router.",
                updatedHistoryById.Remark
            );
            Assert.Equal(initialTotalIncidentCount,service.GetAllIncidents().Count); 
        }
    }
}
