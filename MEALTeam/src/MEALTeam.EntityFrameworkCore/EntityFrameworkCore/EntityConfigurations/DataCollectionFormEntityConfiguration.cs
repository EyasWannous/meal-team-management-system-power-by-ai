using MEALTeam.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class DataCollectionFormEntityConfiguration : IEntityTypeConfiguration<DataCollectionForm>
{
    public void Configure(EntityTypeBuilder<DataCollectionForm> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "DataCollectionForms", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FormName).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.FormType).IsRequired().HasMaxLength(128);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(64);
        builder.Property(x => x.ProjectId).IsRequired();

        builder.HasIndex(x => x.ProjectId);
    }
}



