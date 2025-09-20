using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks.Activities;
using MEALTeam.Projects.LogicalFrameworks.Indicators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class LogicalFrameworkEntityConfiguration : IEntityTypeConfiguration<LogicalFramework>
{
    public void Configure(EntityTypeBuilder<LogicalFramework> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "LogicalFrameworks", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(LogicalFrameworkConsts.MaxStatusLength);

        builder.Property(x => x.ApprovedBy)
            .HasMaxLength(LogicalFrameworkConsts.MaxApprovedByLength);

        builder.Property(x => x.ApprovedDate);

        builder.Property(x => x.ProjectId)
            .IsRequired();

        builder.HasIndex(x => x.ProjectId);
    }
}


