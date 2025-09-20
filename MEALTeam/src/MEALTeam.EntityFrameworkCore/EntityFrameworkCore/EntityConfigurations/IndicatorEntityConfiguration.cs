using MEALTeam.Projects.LogicalFrameworks.Indicators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class IndicatorEntityConfiguration : IEntityTypeConfiguration<Indicator>
{
    public void Configure(EntityTypeBuilder<Indicator> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "Indicators", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(IndicatorConsts.MaxNameLength);

        builder.Property(x => x.Description)
            .HasMaxLength(IndicatorConsts.MaxDescriptionLength);

        builder.Property(x => x.Type)
            .IsRequired()
            .HasMaxLength(IndicatorConsts.MaxTypeLength);

        builder.Property(x => x.Unit)
            .IsRequired()
            .HasMaxLength(IndicatorConsts.MaxUnitLength);

        builder.Property(x => x.FrequencyOfMeasurement)
            .HasMaxLength(IndicatorConsts.MaxFrequencyLength);

        builder.HasMany(x => x.IndicatorValues).WithOne(x => x.Indicator).HasForeignKey(x => x.IndicatorId).OnDelete(DeleteBehavior.Cascade);
    }
}


public class IndicatorValueEntityConfiguration : IEntityTypeConfiguration<IndicatorValue>
{
    public void Configure(EntityTypeBuilder<IndicatorValue> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "IndicatorValues", MEALTeamConsts.DbSchema);

        builder.Property(x => x.MeasurementDate)
            .IsRequired();

        builder.Property(x => x.Value)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(IndicatorValueConsts.MaxNotesLength);

        builder.Property(x => x.IndicatorId)
            .IsRequired();

        builder.Property(x => x.CollectedByUserId)
            .IsRequired();

        builder.HasIndex(x => x.IndicatorId);
        builder.HasIndex(x => x.CollectedByUserId);
    }
}