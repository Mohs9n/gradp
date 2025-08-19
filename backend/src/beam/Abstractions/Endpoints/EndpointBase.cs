using Beam.Abstractions.Requests;

namespace Beam.Abstractions.Endpoints;

internal interface EndpointBase
{
    public string Group { get; init; }
    public void MapEndpoint(IEndpointRouteBuilder router);

    // private static IResult Error(ErrorResponse error) => error.ToIResult();
}
