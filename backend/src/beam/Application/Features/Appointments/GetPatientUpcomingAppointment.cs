using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Auth;
using Beam.Configurations.Extensions;
using Beam.Services.Auth.Authorization;

namespace Beam.Application.Features.Appointments;


internal class GetPatientUpcomingAppointment : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;
    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/upcoming/patient", GetPatientUpcomingAppointmentHandler)
            .WithName(nameof(GetPatientUpcomingAppointmentHandler))
            .WithOpenApi(o =>
            {
                o.Summary = "Get active appointment for the patient";
                return o;
            })
            .WithTags(Group)
            .Produces<AppointmentDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .RequireCustomAuthorization(true, AuthRequirements.RequirePatient());
    }

    public async Task<IResult> GetPatientUpcomingAppointmentHandler(
        ICurrentUserProvider currentUserProvider,
        IAppointmentRepository appointmentRepository,
        CancellationToken cancellationToken)
    {
        var userId = currentUserProvider.GetCurrentUser()?.Id;
        if (userId == null)
            return TypedResults.Unauthorized();

        // Get active appointment for the patient
        var appointment = await appointmentRepository.GetUpcompingAppointmentByPatientIdAsync(userId, cancellationToken);

        if (appointment == null)
            return TypedResults.NotFound();

        var dto = new AppointmentDetailDto(
            appointment.Id,
            new AppointmentPersonDto(appointment.Patient.Id, $"{appointment.Patient.Firstname} {appointment.Patient.Lastname}"),
            new AppointmentPersonDto(appointment.Doctor.Id, $"{appointment.Doctor.Firstname} {appointment.Doctor.Lastname}"),
            appointment.AppointmentDateTime,
            appointment.Duration,
            appointment.Type,
            appointment.Status.ToString(),
            appointment.ReasonForVisit,
            appointment.PatientNotes,
            appointment.CreatedAt);

        return TypedResults.Ok(dto);
    }
}


