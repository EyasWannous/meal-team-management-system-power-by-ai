using AutoMapper;
using MEALTeam.Feedbacks;
using MEALTeam.Notifications;
using MEALTeam.Notifications.DTOs;
using MEALTeam.Projects;
using MEALTeam.Projects.DTOs;
using MEALTeam.Projects.DTOs.Indicators;
using MEALTeam.Projects.DTOs.LogicalFrameworks;
using MEALTeam.Projects.DTOs.Projects;
using MEALTeam.Projects.LogicalFrameworks;
using MEALTeam.Projects.LogicalFrameworks.Indicators;
using MEALTeam.Reports;
using MEALTeam.Users.DTOs;
using Volo.Abp.Identity;

namespace MEALTeam;

public class MEALTeamApplicationAutoMapperProfile : Profile
{
    public MEALTeamApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<Project, ProjectDto>();
        CreateMap<Project, ProjectWithSurveyDto>()
            .ForMember(dest => dest.Url, opt => opt.Ignore())
            .ForMember(dest => dest.OfflineUrl, opt => opt.Ignore())
            .ForMember(dest => dest.PreviewUrl, opt => opt.Ignore())
            .ForMember(dest => dest.SurveyName, opt => opt.Ignore()
        );
        CreateMap<CreateProjectDto, Project>();

        CreateMap<LogicalFramework, LogicalFrameworkDto>();
        CreateMap<CreateLogicalFrameworkDto, LogicalFrameworkDto>();
        CreateMap<UpdateLogicalFrameworkDto, LogicalFrameworkDto>();

        CreateMap<LogicalFrameworkItem, LogicalFrameworkItemDto>();
        CreateMap<CreateLogicalFrameworkItemDto, LogicalFrameworkItemDto>();
        CreateMap<UpdateLogicalFrameworkItemDto, LogicalFrameworkItemDto>();

        CreateMap<Feedback, FeedbackDto>()
            .ForMember(dest => dest.SubmitterName, opt => opt.Ignore())
            .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name)
        );
        
        CreateMap<CreateUpdateFeedbackDto, Feedback>();

        CreateMap<Indicator, IndicatorDto>();
        CreateMap<CreateIndicatorDto, Indicator>();
        CreateMap<UpdateIndicatorDto, Indicator>();

        CreateMap<IndicatorValue, IndicatorValueDto>();
        CreateMap<CreateIndicatorValueDto, IndicatorValue>();

        CreateMap<IdentityUser, IdentityUserWithRolesDto>();

        CreateMap<Report, ReportDto>();

        CreateMap<ProjectUser, ProjectUserDto>();

        CreateMap<NotificationOutbox, NotificationOutboxDto>();
    }
}
