namespace Backend.Application.Features.Queries.GetBySlugQuery;

public record GetBySlugQuery
{
    // dto
}

internal class GetBySlugQueryHandler : IRequestHandler<GetBySlugQuery, GetBySlugQueryResult>
{
    public GetBySlugQueryHandler()
    {
        // inject services
    }
    public async Task<GetBySlugQueryResult> Handle(GetBySlugQuery request, CancellationToken cancellationToken)
    {
        // implement query handling logic
        return new GetBySlugQueryResult();
    }
}