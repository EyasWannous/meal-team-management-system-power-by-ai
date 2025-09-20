using MEALTeam.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.Identity;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class UserNotificationEntityConfiguration : IEntityTypeConfiguration<UserNotificationOutbox>
{
    public void Configure(EntityTypeBuilder<UserNotificationOutbox> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "UserNotifications", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasOne<NotificationOutbox>()
            .WithMany()
            .HasForeignKey(x => x.NotificationOutboxId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}