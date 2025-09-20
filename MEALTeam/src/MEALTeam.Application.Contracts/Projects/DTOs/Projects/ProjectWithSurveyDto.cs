using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Projects.DTOs.Projects;

public class ProjectWithSurveyDto : AuditedEntityDto<Guid>
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ProjectStatus Status { get; set; }
    public string? Location { get; set; }
    public Guid? ProjectManagerId { get; set; }
    public Guid? MealOfficerId { get; set; }
    public ProjectPriority Priority { get; set; }
    public string? Category { get; set; }
    public string? Objectives { get; set; }
    public string? ExpectedOutcomes { get; set; }
    public string? FormId { get; set; }
    public string? Url { get; set; }
    public string? PreviewUrl { get;  set; }
    public string? OfflineUrl { get; set; }
    public string? SurveyName { get; set; }
    public List<ProjectUserDto> ProjectUsers { get; set; } = new List<ProjectUserDto>();
}
