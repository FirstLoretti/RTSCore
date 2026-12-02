using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using RTSCore.Application;
using RTSCore.Domain.Entities.Users;

namespace RTSCore.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Id).HasConversion(
            id => id.Value,
            dbValue => new UserId(dbValue)
        );

        builder.HasIndex(u => u.Name).IsUnique();
    }
}