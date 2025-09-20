using MEALTeam.KoboToolBoxClients.DTOs;
using System.Collections.Generic;

namespace MEALTeam.KoboToolBoxServices.DTOs;

public class ExportXMLRequestDto
{
    public bool FieldsFromAllVersions { get; set; } = true;
    public List<string> Fields { get; set; } = [];
    public string GroupSep { get; set; } = "/";
    public bool HierarchyInLabels { get; set; } = true;
    public string Lang { get; set; } = "_xml";
    public string MultipleSelect { get; set; } = "both";
    public string Type { get; set; } = "csv";
    public bool IncludeMediaUrl { get; set; } = true;
    public Dictionary<string, object>? Query { get; set; }
    public List<int>? SubmissionIds { get; set; }
    public bool? Flatten { get; set; }

    public ExportXMLRequest MapToExportXMLRequest() //TODO: make it mapper
    {
        return new ExportXMLRequest
        {
            FieldsFromAllVersions = FieldsFromAllVersions,
            Fields = Fields,
            GroupSep = GroupSep,
            HierarchyInLabels = HierarchyInLabels,
            Lang = Lang,
            MultipleSelect = MultipleSelect,
            Type = Type,
            IncludeMediaUrl = IncludeMediaUrl,
            Query = Query,
            SubmissionIds = SubmissionIds,
            Flatten = Flatten,
        };
    }
}