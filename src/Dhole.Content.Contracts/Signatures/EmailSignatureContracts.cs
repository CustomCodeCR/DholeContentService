namespace Dhole.Content.Contracts.Signatures;

public sealed record EmailSignatureWriteRequest(Guid Id, int Revision, string? Name, string? Surname,
    string? Job, string? Email, string? Phone, string? Ext, string? Alt);
public sealed record EmailSignatureDto(Guid Id, int Revision, string Name, string Surname, string Job,
    string Email, string Phone, string Ext, string Alt, string TemplateVersion, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc);
public sealed record EmailSignaturePage(IReadOnlyCollection<EmailSignatureDto> Items, int TotalCount);
