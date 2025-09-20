using MEALTeam.Projects;
using MEALTeam.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class ReportEntityConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "Reports", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).IsRequired().HasMaxLength(256);
        builder.Property(x => x.FilePath).HasMaxLength(1024);
        builder.Property(x => x.ProjectId).IsRequired();

        builder.HasIndex(x => x.ProjectId);

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(x => x.ProjectId);
    }
}



