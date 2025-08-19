using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Application.Features.Appointments.Shared;
using Beam.Data.Persistance;
using Beam.Entities.Appointments;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Beam.Application.Features.Appointments;

internal record AvailableSlotsRequestDto(
    string DoctorId,
    DateTime Date
);

internal class GetAvailableSlotsEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Appointments;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/available-slots", GetAvailableSlots)
            .WithName(nameof(GetAvailableSlots))
            .WithOpenApi(o =>
            {
                o.Summary = "Get available appointment slots for a doctor on a specific date";
                return o;
            })
            .Produces<DoctorTimeSlots>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .WithTags(Group);
    }

    public async Task<IResult> GetAvailableSlots(
        [AsParameters] AvailableSlotsRequestDto request,
        IAppointmentRepository appointmentRepository,
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        // Find the doctor
        var doctor = await dbContext.Doctors
            .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken);

        if (doctor == null)
            return AppointmentErrors.DoctorNotFound();

        // Get available slots using repository
        var availableSlots = await appointmentRepository.GetAvailableSlotsAsync(
            request.DoctorId,
            request.Date,
            cancellationToken);

        // Get the doctor's schedule for the day
        var requestDate = request.Date.Date;
        var workStart = new DateTime(requestDate.Year, requestDate.Month, requestDate.Day, 
            doctor.WorkStart.Hours, doctor.WorkStart.Minutes, 0);
            
        var workEnd = new DateTime(requestDate.Year, requestDate.Month, requestDate.Day,
            doctor.WorkEnd.Hours, doctor.WorkEnd.Minutes, 0);

        return TypedResults.Ok(new DoctorTimeSlots(
            doctor.Id,
            doctor.Fullname,
            requestDate,
            workStart,
            workEnd,
            availableSlots
        ));
    }
}

internal class AvailableSlotsRequestValidator : AbstractValidator<AvailableSlotsRequestDto>
{
    public AvailableSlotsRequestValidator()
    {
        RuleFor(x => x.DoctorId)
            .NotEmpty();

        RuleFor(x => x.Date)
            .NotEmpty()
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("Date must be today or in the future");
    }
}

internal record DoctorTimeSlots(string DoctorId, string DoctorName, DateTime Date, DateTime WorkStart, DateTime WorkEnd, List<DateTime> AvailableSlots);
