using MEALTeam.Feedbacks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class FeedbackEntityConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "Feedbacks", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Content).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.DateReceived).IsRequired();
        builder.Property(x => x.Priority).HasMaxLength(64);
        builder.Property(x => x.Category).HasMaxLength(64);
        builder.Property(x => x.ProjectId).IsRequired();
        builder.Property(x => x.IsBeneficiary).HasDefaultValue(true).IsRequired();
        builder.Property(x => x.IsBeneficiary).HasDefaultValue(true).IsRequired();
        builder.Property(x => x.VolunteerId);

        builder.HasIndex(x => x.ProjectId);  
    }
}



