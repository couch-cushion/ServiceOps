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
    }
}
