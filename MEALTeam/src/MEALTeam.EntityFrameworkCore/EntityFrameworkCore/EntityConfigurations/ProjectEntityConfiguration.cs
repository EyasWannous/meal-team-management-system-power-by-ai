using MEALTeam.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace MEALTeam.EntityFrameworkCore.EntityConfigurations;

public class ProjectEntityConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "Projects", MEALTeamConsts.DbSchema);
        builder.ConfigureByConvention();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ProjectConsts.MaxNameLength);

        builder.Property(x => x.Description)
            .HasMaxLength(ProjectConsts.MaxDescriptionLength);

        builder.Property(x => x.Location)
            .HasMaxLength(ProjectConsts.MaxLocationLength);

        builder.Property(x => x.Category)
            .HasMaxLength(ProjectConsts.MaxCategoryLength);

        builder.Property(x => x.Objectives)
            .HasMaxLength(ProjectConsts.MaxObjectivesLength);

        builder.Property(x => x.ExpectedOutcomes)
            .HasMaxLength(ProjectConsts.MaxExpectedOutcomesLength);

        builder.Property(x => x.Status)
            .HasConversion<int>();

        builder.Property(x => x.Priority)
            .HasConversion<int>();

        var navigation = builder.Metadata.FindNavigation(nameof(Project.ProjectUsers));
        navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(x => x.ProjectManager).WithMany().HasForeignKey(x => x.ProjectManagerId);
        
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.Status);
    }
}

public class ProjectUserEntityConfiguration : IEntityTypeConfiguration<ProjectUser>
{
    public void Configure(EntityTypeBuilder<ProjectUser> builder)
    {
        builder.ToTable(MEALTeamConsts.DbTablePrefix + "ProjectUsers", MEALTeamConsts.DbSchema);

        builder.Property<Guid>("Id");
        builder.HasKey("Id");

        builder.Property(u => u.UserId)
            .IsRequired();

        builder.Property(u => u.AssignedDate);

        builder.HasIndex(x => x.ProjectId);
        builder.HasIndex(u => u.UserId);

    }
}

