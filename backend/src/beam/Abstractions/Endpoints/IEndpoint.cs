namespace Beam.Abstractions.Endpoints;

internal interface IEndpoint
{
    public string Group { get; init; }
    public void MapEndpoint(IEndpointRouteBuilder router);
}
