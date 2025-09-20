using MEALTeam.Evaluations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class EvaluationEntityConfiguration : IEntityTypeConfiguration<Evaluation>
{
    public void Configure(EntityTypeBuilder<Evaluation> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "Evaluations", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).IsRequired().HasMaxLength(128);
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();
        builder.Property(x => x.Status).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Methodology).HasMaxLength(2000);
        builder.Property(x => x.ProjectId).IsRequired();
        builder.Property(x => x.ResponsibleUserId).IsRequired();

        builder.HasIndex(x => x.ProjectId);
        builder.HasIndex(x => x.ResponsibleUserId);

        var nav = builder.Metadata.FindNavigation(nameof(Evaluation.EvaluationFindings));
        nav?.SetPropertyAccessMode(PropertyAccessMode.Field);
        
        builder.OwnsMany<EvaluationFinding>(x => x.EvaluationFindings, evaluationFindings =>
        {
            evaluationFindings.ToTable(MEALTeamConsts.DbTablePrefix + "EvaluationFindings", MEALTeamConsts.DbSchema);

            evaluationFindings.Property(x => x.FindingType).IsRequired().HasMaxLength(128);
            evaluationFindings.Property(x => x.Description).IsRequired().HasMaxLength(2000);
            evaluationFindings.Property(x => x.Recommendation).IsRequired().HasMaxLength(2000);
            evaluationFindings.Property(x => x.Priority).IsRequired().HasMaxLength(64);
            evaluationFindings.Property(x => x.ResponsiblePerson).IsRequired().HasMaxLength(128);
            evaluationFindings.Property(x => x.EvaluationId).IsRequired();

            evaluationFindings.HasIndex(x => x.EvaluationId);
        });
    }
}


