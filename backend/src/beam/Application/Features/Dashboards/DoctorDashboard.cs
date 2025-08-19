namespace Beam.Application.Features.Dashboards;

using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Configurations.Extensions;
using Beam.Data.Persistance;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using Microsoft.EntityFrameworkCore;

internal class DoctorDashboard : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Dashboards;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/doctor", DoctorDashboardPage)
            .WithName(nameof(DoctorDashboardPage))
            .WithTags(Group)
            .RequireCustomAuthorization(true, [AuthRequirements.RequireRole(Roles.Doctor)])
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private async Task<IResult> DoctorDashboardPage(
        AppDbContext dbContext,
        ICurrentUserProvider currentUserProvider,
        CancellationToken cancellationToken
    )
    {
        var doctorID = currentUserProvider.GetCurrentUser().Id;
        // var allAppointments = await dbContext.Appointments
        // .Where(a => a.DoctorId == doctorID)
        // .CountAsync(cancellationToken);


        var completedAppointments = await dbContext.Appointments
            .Where(a => a.DoctorId == doctorID && a.Status == Entities.Appointments.AppointmentStatus.Completed)
            .CountAsync(cancellationToken);

        var activeAppointments = await dbContext.Appointments
            .Where(a => a.DoctorId == doctorID &&
                a.AppointmentDateTime >= DateTime.UtcNow &&
             (a.Status == Entities.Appointments.AppointmentStatus.Confirmed
                || a.Status == Entities.Appointments.AppointmentStatus.InProgress || a.Status == Entities.Appointments.AppointmentStatus.Scheduled))
            .Include(a => a.Patient)
            .Select(a => new
            {
                a.Id,
                a.PatientId,
                PatientName = $"{a.Patient.Firstname} {a.Patient.Lastname}",
                a.AppointmentDateTime,
                a.Status,
            })
            .AsNoTracking()
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync(cancellationToken);

        var dashboardData = new
        {
            CompletedAppointmentsCount = completedAppointments,
            ActiveAppointments = activeAppointments
        };

        return TypedResults.Json(dashboardData);
    }
}