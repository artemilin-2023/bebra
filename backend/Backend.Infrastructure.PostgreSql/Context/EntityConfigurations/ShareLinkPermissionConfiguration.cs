using Backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.PostgreSql.Context.EntityConfigurations;

public sealed class ShareLinkPermissionConfiguration : IEntityTypeConfiguration<ShareLinkPermission>
{
    public void Configure(EntityTypeBuilder<ShareLinkPermission> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.ShareLinkId)
            .IsRequired();

        builder.Property(x => x.PermissionType)
            .IsRequired()
            .HasConversion<int>();

        builder.HasIndex(x => x.ShareLinkId);

        builder.HasOne(x => x.ShareLink)
            .WithMany()
            .HasForeignKey(x => x.ShareLinkId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
