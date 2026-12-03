\# ServiceOps



\*\*An ASP.NET Core IT incident management application\*\*



\## Overview



ServiceOps is a software engineering project for managing IT incidents and tracking their progress.



The project is being developed incrementally, with an emphasis on clean application design, business rules, automated testing, documentation and professional software delivery practices.



\## Technology Stack



\- C# / ASP.NET Core

\- .NET 10

\- REST APIs

\- Docker

\- Git and GitHub

\- xUnit (testing setup in progress)



\## Current Features



\- Create incidents with a title and description

\- Retrieve incidents by ID or list all incidents

\- Manage incident status transitions

\- Record progress remarks

\- Store incident activity history in memory

\- Return appropriate HTTP responses for status-update outcomes



\## Incident Lifecycle



`Open → InProgress → Resolved`



Additional progress remarks are permitted while an incident is InProgress.



Invalid status transitions are rejected.



\## Project Structure



\- `src/ServiceOps.Web/` — Application source code

\- `tests/ServiceOps.Tests/` — Automated test project

\- `Dockerfile` — Instructions for building the application container

\- `.dockerignore` — Exclusions from the Docker build context

\- `ServiceOps.slnx` — .NET solution



\## Running Locally



From the repository root, with a compatible .NET SDK installed:



`dotnet run --project src/ServiceOps.Web`



\## Building and Testing



Build:



`dotnet build ServiceOps.slnx`



Run automated tests:



`dotnet test ServiceOps.slnx`



Note: The test project has been added, but the intended incident business-rule tests have not yet been verified.



\## Current Limitations



\- Incident data is stored in memory and is lost when the application restarts.

\- PostgreSQL persistence has not yet been implemented in ServiceOps.

\- Authentication and role-based authorisation are planned.

\- The user-facing application interface is planned.

\- Activity history and timestamp handling require final verification.



\## Planned Development



1\. Automated tests and continuous integration

2\. First functional web interface

3\. PostgreSQL and Entity Framework Core persistence

4\. Authentication and role-based access

5\. React and TypeScript frontend

6\. Deployment and further testing



\## Development Approach



Each feature is developed through requirements, implementation, testing, code review, documentation and Git-based version control.

