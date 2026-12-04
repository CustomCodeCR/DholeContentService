using System.Net.Mail;
using CustomCodeFramework.Core.Domain.Entities;

namespace Dhole.Content.Domain.Signatures;

public sealed record SignatureFields(string? Name, string? Surname, string? Job, string? Email,
    string? Phone, string? Ext, string? Alt)
{
    public SignatureFields Normalize()
    {
        static string Clean(string? value, int max)
        {
            var result = (value ?? "").Trim().Normalize();
            if (result.Length > max || result.Any(char.IsControl)) throw new ArgumentException("Invalid signature field.");
            return result;
        }
        var name = Clean(Name, 100);
        var surname = Clean(Surname, 100);
        var job = Clean(Job, 100);
        var email = Clean(Email, 120);
        var phone = Clean(Phone, 40);
        var ext = Clean(Ext, 12);
        var alt = Clean(Alt, 40);
        if (name.Length == 0) throw new ArgumentException("Name is required.");
        if (email.Length > 0 && (!MailAddress.TryCreate(email, out var address) ||
            !string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Invalid email.");
        if (ext.Length > 0 && (phone.Length == 0 || ext.Any(c => c is < '0' or > '9')))
            throw new ArgumentException("Extension requires a primary phone and digits.");
        return new(name, surname, job, email, phone, ext, alt);
    }
}

public sealed class EmailSignature : SoftDeletableAggregateRoot<Guid>
{
    public const string CurrentTemplateVersion = "1.0.3";
    private EmailSignature() { }
    private EmailSignature(Guid id, SignatureFields data, Guid? actor) : base(id)
    {
        if (id == Guid.Empty) throw new ArgumentException("Invalid signature id.");
        Apply(data.Normalize());
        Revision = 1;
        MarkAsCreated(DateTime.UtcNow, actor?.ToString());
    }

    public string Name { get; private set; } = "";
    public string Surname { get; private set; } = "";
    public string Job { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string Phone { get; private set; } = "";
    public string Ext { get; private set; } = "";
    public string Alt { get; private set; } = "";
    public string TemplateVersion { get; private set; } = CurrentTemplateVersion;
    public int Revision { get; private set; }
    public SignatureFields Fields() => new(Name, Surname, Job, Email, Phone, Ext, Alt);
    public static EmailSignature Create(Guid id, SignatureFields data, Guid? actor) => new(id, data, actor);
    public void Update(SignatureFields data, Guid? actor)
    {
        if (IsDeleted) throw new InvalidOperationException("Deleted signature.");
        Apply(data.Normalize());
        Revision++;
        MarkAsUpdated(DateTime.UtcNow, actor?.ToString());
    }
    public void Delete(Guid? actor)
    {
        if (IsDeleted) return;
        Revision++;
        MarkAsDeleted(DateTime.UtcNow, actor?.ToString());
    }
    private void Apply(SignatureFields data)
    {
        Name = data.Name!; Surname = data.Surname!; Job = data.Job!; Email = data.Email!;
        Phone = data.Phone!; Ext = data.Ext!; Alt = data.Alt!;
    }
}
