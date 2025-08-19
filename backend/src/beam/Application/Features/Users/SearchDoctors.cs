using System.ComponentModel;
using System.Security.Claims;
using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Configurations.Extensions;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using FluentValidation;
using Mapster;

namespace Beam.Application.Features.Users;

internal class SearchDoctorsEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    internal record DoctorSearchRequestDto(
        string? Specialization = null,
        string? SearchQuery = null,
        decimal? MaxConsultationFee = null,
        bool? IsApproved = null,
        [property: DefaultValue(1)] int Page = 1,
        [property: DefaultValue(10)] int PageSize = 10
    );

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapGet($"{Group}/doctors/search", SearchDoctors)
            .WithName(nameof(SearchDoctors))
            .WithOpenApi(o =>
            {
                o.Summary = "Search for doctors based on various criteria";
                var isApprovedParam = o.Parameters.FirstOrDefault(p =>
                    p.Name == nameof(DoctorSearchRequestDto.IsApproved)
                );
                isApprovedParam!.Description = "Filter by approval status (Admin Only, normal users will always get approved doctors)";
                return o;
            })
            .WithTags(Group)
            .RequireCustomAuthorization()
            .Produces<PaginatedResponse<DoctorSummaryDto>>()
            .AllowAnonymous();
    }

    public async Task<IResult> SearchDoctors(
        [AsParameters] DoctorSearchRequestDto request,
        IDoctorRepository doctorRepository,
        ICurrentUserProvider userProvider,
        CancellationToken cancellationToken
    )
    {
        var user = userProvider.GetCurrentUser();
        var role = user!.Role;

        bool? isApproved = true;
        if (role is Roles.Admin)
        {
            if (request.IsApproved is not null)
                isApproved = request.IsApproved.Value;
            else
                isApproved = null;
        }

        var (doctors, totalCount) = await doctorRepository.SearchDoctorsAsync(
            request.Specialization,
            request.SearchQuery,
            request.MaxConsultationFee,
            isApproved,
            request.Page,
            request.PageSize,
            cancellationToken
        );

        var doctorDtos = doctors.Adapt<List<DoctorSummaryDto>>();

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var response = new PaginatedResponse<DoctorSummaryDto>(
            doctorDtos,
            new(request.Page, request.PageSize, totalPages, totalCount)
        );

        return TypedResults.Ok(response);
    }
}

internal class DoctorSearchRequestValidator
    : AbstractValidator<SearchDoctorsEndpoint.DoctorSearchRequestDto>
{
    public DoctorSearchRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);

        RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(50);

        RuleFor(x => x.MaxConsultationFee)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxConsultationFee.HasValue);

        RuleFor(x => x.SearchQuery).MaximumLength(100);
    }
}

