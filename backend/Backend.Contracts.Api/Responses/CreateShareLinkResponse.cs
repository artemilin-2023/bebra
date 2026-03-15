namespace Backend.Contracts.Api.Responses;

public record CreateShareLinkResponse
{
    public required string Slug { get; init; }
}
