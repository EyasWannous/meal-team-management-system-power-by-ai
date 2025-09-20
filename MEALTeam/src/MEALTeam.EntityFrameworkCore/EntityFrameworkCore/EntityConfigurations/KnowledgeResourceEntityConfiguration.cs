using MEALTeam.Knowledge;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class KnowledgeResourceEntityConfiguration : IEntityTypeConfiguration<KnowledgeResource>
{
    public void Configure(EntityTypeBuilder<KnowledgeResource> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "KnowledgeResources", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.Type)
            .HasMaxLength(64);

        builder.Property(x => x.FilePath)
            .HasMaxLength(1024);

        builder.Property(x => x.Tags)
            .HasMaxLength(512);

        builder.HasIndex(x => x.Title);
    }
}


