using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;

namespace Beam.Application.Features.Dashboards;

internal class AdminDashboard : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Dashboards;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/admin", AdminDashboardPage)
            .WithName(nameof(AdminDashboardPage))
            .WithTags(Group)
            .RequireCustomAuthorization(true, [AuthRequirements.RequireRole(Roles.Admin)])
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private IResult AdminDashboardPage(AppDbContext dbContext, CancellationToken cancellationToken)
    {
        var appointmentsCount = dbContext.Appointments.Count();
        var patientsCount = dbContext.Patients.Count();
        var doctorsCount = dbContext.Doctors.Count();
        var scansCount = dbContext.MRIScans.Count();

        var dashboardData = new
        {
            AppointmentsCount = appointmentsCount,
            PatientsCount = patientsCount,
            DoctorsCount = doctorsCount,
            ScansCount = scansCount
        };

        return TypedResults.Json(dashboardData);
    }
}