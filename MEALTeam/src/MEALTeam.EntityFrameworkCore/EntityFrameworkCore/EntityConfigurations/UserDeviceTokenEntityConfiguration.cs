using MEALTeam.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class UserDeviceTokenEntityConfiguration : IEntityTypeConfiguration<UserDeviceToken>
{
    public void Configure(EntityTypeBuilder<UserDeviceToken> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "UserDeviceTokens", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();
        builder.HasKey(d => d.Id);
        builder.HasIndex(d => d.FCMDeviceToken).IsUnique();
        builder.Property(d => d.FCMDeviceToken).IsRequired().HasMaxLength(500);
        builder.Property(d => d.DeviceId).HasMaxLength(500);
        builder.Property(d => d.DeviceType).IsRequired();
        builder.Property(d => d.Name).HasMaxLength(100);
    }
}