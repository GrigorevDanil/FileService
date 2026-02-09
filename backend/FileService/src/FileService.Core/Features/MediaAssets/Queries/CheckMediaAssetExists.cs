using FileService.Domain.MediaAssets.ValueObjects;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using SharedService.Core.Handlers;
using SharedService.Framework.Endpoints;

namespace FileService.Core.Features.MediaAssets.Queries;

public sealed class CheckMediaAssetExistsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapGet(
            "/files/{mediaAssetId:guid}/exists", async Task<EndpointResult<bool>>(
                [FromRoute] Guid mediaAssetId,
                [FromServices] CheckMediaAssetExistsHandler handler,
                CancellationToken cancellationToken) =>
            await handler.Handle(new CheckMediaAssetExistsQuery(mediaAssetId), cancellationToken))
            .MapToApiVersion(1);
    }
}

public sealed record CheckMediaAssetExistsQuery(Guid MediaAssetId) : IQuery;

public sealed class CheckMediaAssetExistsHandler : IQueryHandler<CheckMediaAssetExistsQuery, bool>
{
    private readonly IReadDbContext _dbContext;

    public CheckMediaAssetExistsHandler(IReadDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(
        CheckMediaAssetExistsQuery query,
        CancellationToken cancellationToken = new CancellationToken())
    => await _dbContext.MediaAssetsRead.AnyAsync(x => x.Id == MediaAssetId.Of(query.MediaAssetId), cancellationToken);
}