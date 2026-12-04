using CustomCodeFramework.Postgres.EntityFramework.Configurations;
using Dhole.Content.Domain.Signatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dhole.Content.Persistence.Configurations.Signatures;

internal sealed class EmailSignatureConfiguration : EntityTypeConfigurationBase<EmailSignature, Guid>
{
    public override void Configure(EntityTypeBuilder<EmailSignature> builder)
    {
        base.Configure(builder);
        builder.ToTable("email_signatures");
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Surname).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Job).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Ext).HasMaxLength(12).IsRequired();
        builder.Property(x => x.Alt).HasMaxLength(40).IsRequired();
        builder.Property(x => x.TemplateVersion).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Revision).IsConcurrencyToken();
        builder.HasIndex(x => new { x.Name, x.Surname }).HasFilter("is_deleted = false");
    }
}
