using MEALTeam.Analyses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class AiAnalysisEntityConfiguration : IEntityTypeConfiguration<AiAnalysis>
{
    public void Configure(EntityTypeBuilder<AiAnalysis> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "AIAnalyses", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).IsRequired().HasMaxLength(128);
        builder.Property(x => x.AnalysisDate).IsRequired();
        builder.Property(x => x.Results).HasMaxLength(4000);
        builder.Property(x => x.Recommendations).HasMaxLength(4000);
        builder.Property(x => x.DataSource).HasMaxLength(512);
        builder.Property(x => x.ProjectId).IsRequired();

        builder.HasIndex(x => x.ProjectId);
    }
}
