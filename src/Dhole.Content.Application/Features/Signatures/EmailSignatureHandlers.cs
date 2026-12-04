using CustomCodeFramework.Core.Results;
using CustomCodeFramework.Cqrs.Commands;
using CustomCodeFramework.Cqrs.Queries;
using CustomCodeFramework.Persistence.Abstractions;
using Dhole.Content.Application.Abstractions.Repositories;
using Dhole.Content.Application.Abstractions.Auditing;
using Dhole.Content.Application.Abstractions.Messaging;
using Dhole.Content.Contracts.Signatures;
using Dhole.Content.Domain.Signatures;

namespace Dhole.Content.Application.Signatures;

public sealed record BrowseEmailSignaturesQuery(string? Search, int Offset, int Limit) : IQuery<EmailSignaturePage>;
public sealed record GetEmailSignatureQuery(Guid Id) : IQuery<Result<EmailSignatureDto>>;
public sealed record CreateEmailSignatureCommand(EmailSignatureWriteRequest Data, Guid? Actor) : ICommand<Result<EmailSignatureDto>>;
public sealed record UpdateEmailSignatureCommand(Guid Id, EmailSignatureWriteRequest Data, Guid? Actor) : ICommand<Result<EmailSignatureDto>>;
public sealed record DeleteEmailSignatureCommand(Guid Id, int Revision, Guid? Actor) : ICommand<Result>;

public static class EmailSignatureErrors
{
    public static readonly Error NotFound = new("Content.EmailSignatureNotFound", "No se encontró la firma.");
    public static readonly Error Invalid = new("Content.InvalidEmailSignatureData", "Verifica el nombre, correo y los demás campos.");
    public static readonly Error Conflict = new("Content.EmailSignatureVersionConflict", "La firma cambió. Vuelve a cargar los datos.");
}

internal static class EmailSignatureMapping
{
    public static SignatureFields Fields(EmailSignatureWriteRequest d) => new(d.Name, d.Surname, d.Job, d.Email, d.Phone, d.Ext, d.Alt);
    public static EmailSignatureDto Map(EmailSignature s) => new(s.Id, s.Revision, s.Name, s.Surname, s.Job, s.Email,
        s.Phone, s.Ext, s.Alt, s.TemplateVersion, s.CreatedAtUtc, s.UpdatedAtUtc);
    public static async Task RecordMutation(EmailSignature s, string action, Guid? actor,
        IContentAuditService audit, IIntegrationEventOutboxWriter outbox, CancellationToken ct)
    {
        // Only identifiers and revisions enter the durable event stream; contact data stays in authorized REST.
        var payload = new { s.Id, s.Revision, s.TemplateVersion, Action = action };
        await audit.PublishAsync(new ContentAuditEvent("content.email-signature." + action, action, "EmailSignature",
            s.Id, actor, Payload: payload), ct);
        await outbox.WriteAsync("content.email-signature.changed.v1", "content.email-signature.changed.v1", payload,
            cancellationToken: ct);
    }
}

public sealed class BrowseEmailSignaturesQueryHandler(IEmailSignatureRepository repository)
    : IQueryHandler<BrowseEmailSignaturesQuery, EmailSignaturePage>
{
    public async Task<EmailSignaturePage> HandleAsync(BrowseEmailSignaturesQuery query, CancellationToken ct = default)
    {
        var (items, total) = await repository.BrowseAsync(query.Search, Math.Max(0, query.Offset), Math.Clamp(query.Limit, 1, 100), ct);
        return new(items.Select(EmailSignatureMapping.Map).ToArray(), total);
    }
}
public sealed class GetEmailSignatureQueryHandler(IEmailSignatureRepository repository)
    : IQueryHandler<GetEmailSignatureQuery, Result<EmailSignatureDto>>
{
    public async Task<Result<EmailSignatureDto>> HandleAsync(GetEmailSignatureQuery query, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(query.Id, ct);
        return entity is null || entity.IsDeleted ? Result.Failure<EmailSignatureDto>(EmailSignatureErrors.NotFound)
            : Result.Success(EmailSignatureMapping.Map(entity));
    }
}
public sealed class CreateEmailSignatureCommandHandler(IEmailSignatureRepository repository, IUnitOfWork unitOfWork,
    IContentAuditService audit, IIntegrationEventOutboxWriter outbox) : ICommandHandler<CreateEmailSignatureCommand, Result<EmailSignatureDto>>
{
    public async Task<Result<EmailSignatureDto>> HandleAsync(CreateEmailSignatureCommand command, CancellationToken ct = default)
    {
        EmailSignature entity;
        try { entity = EmailSignature.Create(command.Data.Id, EmailSignatureMapping.Fields(command.Data), command.Actor); }
        catch (ArgumentException) { return Result.Failure<EmailSignatureDto>(EmailSignatureErrors.Invalid); }
        var prior = await repository.GetByIdAsync(entity.Id, ct);
        if (prior is not null)
            return !prior.IsDeleted && prior.Fields() == entity.Fields()
                ? Result.Success(EmailSignatureMapping.Map(prior))
                : Result.Failure<EmailSignatureDto>(EmailSignatureErrors.Conflict);
        await repository.AddAsync(entity, ct);
        await EmailSignatureMapping.RecordMutation(entity, "created", command.Actor, audit, outbox, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success(EmailSignatureMapping.Map(entity));
    }
}
public sealed class UpdateEmailSignatureCommandHandler(IEmailSignatureRepository repository, IUnitOfWork unitOfWork,
    IContentAuditService audit, IIntegrationEventOutboxWriter outbox) : ICommandHandler<UpdateEmailSignatureCommand, Result<EmailSignatureDto>>
{
    public async Task<Result<EmailSignatureDto>> HandleAsync(UpdateEmailSignatureCommand command, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, ct);
        if (entity is null || entity.IsDeleted) return Result.Failure<EmailSignatureDto>(EmailSignatureErrors.NotFound);
        if (command.Data.Id != entity.Id || entity.Revision != command.Data.Revision)
            return Result.Failure<EmailSignatureDto>(EmailSignatureErrors.Conflict);
        try
        {
            var data = EmailSignatureMapping.Fields(command.Data).Normalize();
            if (entity.Fields() == data) return Result.Success(EmailSignatureMapping.Map(entity));
            entity.Update(data, command.Actor);
        }
        catch (ArgumentException) { return Result.Failure<EmailSignatureDto>(EmailSignatureErrors.Invalid); }
        await EmailSignatureMapping.RecordMutation(entity, "updated", command.Actor, audit, outbox, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success(EmailSignatureMapping.Map(entity));
    }
}
public sealed class DeleteEmailSignatureCommandHandler(IEmailSignatureRepository repository, IUnitOfWork unitOfWork,
    IContentAuditService audit, IIntegrationEventOutboxWriter outbox) : ICommandHandler<DeleteEmailSignatureCommand, Result>
{
    public async Task<Result> HandleAsync(DeleteEmailSignatureCommand command, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, ct);
        if (entity is null || entity.IsDeleted) return Result.Success();
        if (entity.Revision != command.Revision) return Result.Failure(EmailSignatureErrors.Conflict);
        entity.Delete(command.Actor);
        await EmailSignatureMapping.RecordMutation(entity, "deleted", command.Actor, audit, outbox, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
