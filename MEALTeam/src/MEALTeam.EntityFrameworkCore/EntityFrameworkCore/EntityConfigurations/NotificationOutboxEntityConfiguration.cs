using MEALTeam.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class NotificationOutboxEntityConfiguration : IEntityTypeConfiguration<NotificationOutbox>
{
    public void Configure(EntityTypeBuilder<NotificationOutbox> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "NotificationOutboxs", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();
    }
}
