using CustomCodeFramework.Cqrs.Dispatching;
using CustomCodeFramework.Core.Results;
using Dhole.Content.Api.Authorization;
using Dhole.Content.Api.Extensions;
using Dhole.Content.Application.Signatures;
using Dhole.Content.Contracts.Signatures;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Content.Api.Endpoints;

public static class EmailSignatureEndpoints
{
    public static IEndpointRouteBuilder MapEmailSignatureEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/content/email-signatures").WithTags("Corporate Email Signatures").RequireAuthorization()
            .RequireScope(SignatureScopeNames.View);
        group.MapGet("/", async (string? search, int? offset, int? limit, IQueryDispatcher dispatcher, CancellationToken ct) =>
            EndpointResults.Ok(await dispatcher.DispatchAsync(new BrowseEmailSignaturesQuery(search, offset ?? 0, limit ?? 50), ct)))
            .RequireScope(SignatureScopeNames.View);
        group.MapGet("/realtime-access", () => Results.Ok(new { allowed = true }))
            .RequireScope(SignatureScopeNames.Subscribe);
        group.MapGet("/{id:guid}", async (Guid id, IQueryDispatcher dispatcher, HttpContext context, CancellationToken ct) =>
            ToResponse(await dispatcher.DispatchAsync(new GetEmailSignatureQuery(id), ct), context))
            .RequireScope(SignatureScopeNames.ViewDetail);
        group.MapPost("/", async (EmailSignatureWriteRequest request, ICommandDispatcher dispatcher, HttpContext context, CancellationToken ct) =>
            await Mutate(async () => ToResponse(await dispatcher.DispatchAsync(new CreateEmailSignatureCommand(request, context.GetCurrentUserId()), ct), context)))
            .RequireScope(SignatureScopeNames.Create);
        group.MapPut("/{id:guid}", async (Guid id, EmailSignatureWriteRequest request, ICommandDispatcher dispatcher, HttpContext context, CancellationToken ct) =>
            await Mutate(async () => ToResponse(await dispatcher.DispatchAsync(new UpdateEmailSignatureCommand(id, request, context.GetCurrentUserId()), ct), context)))
            .RequireScope(SignatureScopeNames.Edit);
        group.MapDelete("/{id:guid}", async (Guid id, int revision, ICommandDispatcher dispatcher, HttpContext context, CancellationToken ct) =>
            await Mutate(async () =>
            {
                var result = await dispatcher.DispatchAsync(new DeleteEmailSignatureCommand(id, revision, context.GetCurrentUserId()), ct);
                return result.IsFailure && result.Error.Code == EmailSignatureErrors.Conflict.Code
                    ? Conflict() : EndpointResults.FromResult(result, context);
            })).RequireScope(SignatureScopeNames.Delete);
        return app;
    }
    private static IResult ToResponse<T>(Result<T> result, HttpContext context)
    {
        if (result.IsFailure && result.Error.Code == EmailSignatureErrors.NotFound.Code) return Results.NotFound();
        if (result.IsFailure && result.Error.Code == EmailSignatureErrors.Conflict.Code) return Conflict();
        return EndpointResults.FromResult(result, context);
    }
    private static IResult Conflict() => Results.Conflict(new { code = EmailSignatureErrors.Conflict.Code, message = EmailSignatureErrors.Conflict.Message });
    private static async Task<IResult> Mutate(Func<Task<IResult>> action)
    {
        try { return await action(); }
        catch (DbUpdateConcurrencyException) { return Conflict(); }
        catch (DbUpdateException e) when (e.InnerException is Npgsql.PostgresException { SqlState: "23505" }) { return Conflict(); }
    }
}
