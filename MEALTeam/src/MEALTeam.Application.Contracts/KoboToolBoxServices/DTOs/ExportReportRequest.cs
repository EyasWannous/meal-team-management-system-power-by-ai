using System.Collections.Generic;

namespace MEALTeam.KoboToolBoxServices.DTOs;

public class ExportReportRequest
{
    public bool FieldsFromAllVersions { get; set; } = true;
    public List<string>? Fields { get; set; }
    public string? GroupSep { get; set; }
    public bool HierarchyInLabels { get; set; } = true;
    public string? Lang { get; set; }
    public string? MultipleSelect { get; set; }
    public string? Type { get; set; }
    public bool IncludeMediaUrl { get; set; } = true;
    public Dictionary<string, object>? Query { get; set; }
    public List<int>? SubmissionIds { get; set; }
    public bool? Flatten { get; set; }
}
