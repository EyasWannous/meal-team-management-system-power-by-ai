using MEALTeam.KoboToolBoxClients;
using MEALTeam.KoboToolBoxClients.DTOs;
using MEALTeam.KoboToolBoxServices.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace MEALTeam.KoboToolboxServices;

public class KoboToolboxAppService : MEALTeamAppService, IKoboToolboxAppService, ITransientDependency
{
    private readonly IKoboToolBoxClient _koboToolboxClient;

    public KoboToolboxAppService(IKoboToolBoxClient koboToolboxClient)
    {
        _koboToolboxClient = koboToolboxClient;
    }

    public async Task<List<FormInfo>> GetListFormsAsync()
    {
        return await _koboToolboxClient.ListFormsAsync();
    }

    public async Task<FormDetailsDto> GetFormDetailsAsync(string formUid)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        var result = await _koboToolboxClient.GetFormDetailsAsync(formUid);
        return MapToFormDetailsDto(result);
    }

    public async Task<List<SubmissionDto>> GetSubmissionsAsync(GetSubmissionsRequest input)
    {
        var result = await _koboToolboxClient.GetSubmissionsAsync(input);
        return MapToSubmissionDtos(result);
    }

    //public async Task<SubmissionsWithRepeatsDto> GetSubmissionsWithRepeatsAsync(GetSubmissionsRequest input)
    //{
    //    var result = await _koboToolboxClient.GetSubmissionsWithRepeatsAsync(input);
    //    return MapToSubmissionsWithRepeatsDto(result);
    //}

    public async Task<List<SubmissionDto>> GetJoinedSubmissionsAsync(GetSubmissionsRequest input)
    {
        var result = await _koboToolboxClient.GetJoinedSubmissionsAsync(input);
        return MapToSubmissionDtos(result);
    }

    public async Task<ExportResultDto> ExportSubmissionsAsync(ExportRequest input)
    {
        var (csvContent, excelFilePath) = await _koboToolboxClient.ExportSubmissionsAsync(input);
        return new ExportResultDto
        {
            CsvContent = csvContent,
            FilePath = excelFilePath
        };
    }

    public async Task<ExportResultDto> ExportSubmissionsDirectAsync(string formUid, ExportXMLRequestDto input)
    {
        var (csvContent, filePath) = await _koboToolboxClient.ExportSubmissionsDirectAsync(formUid, input.MapToExportXMLRequest());
        return new ExportResultDto
        {
            CsvContent = csvContent,
            FilePath = filePath
        };
    }

    public async Task<ExportResponse> ExportSubmissionsKoboApiAsync(string formUid, string format = "xls")
    {
        return await _koboToolboxClient.ExportSubmissionsKoboApiAsync(formUid, format);
    }

    //public async Task<ExportResultDto> GetFormReportAsync(string formUid, ExportReportRequest input)
    //{
    //    if (string.IsNullOrWhiteSpace(formUid))
    //        throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

    //    var exportRequest = new ExportXMLRequestDto
    //    {
    //        FieldsFromAllVersions = input.FieldsFromAllVersions,
    //        Fields = input.Fields ?? [],
    //        GroupSep = input.GroupSep ?? "/",
    //        HierarchyInLabels = input.HierarchyInLabels,
    //        Lang = input.Lang ?? "_xml",
    //        MultipleSelect = input.MultipleSelect ?? "both",
    //        Type = input.Type ?? "csv",
    //        IncludeMediaUrl = input.IncludeMediaUrl,
    //        Query = input.Query,
    //        SubmissionIds = input.SubmissionIds,
    //        Flatten = input.Flatten
    //    };

    //    return await ExportSubmissionsDirectAsync(formUid, exportRequest);
    //}

    public async Task<FormReportsDto> GetFormReportsAsync(string formUid, List<string>? reportNames = null)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        var result = await _koboToolboxClient.GetFormReportsAsync(formUid, reportNames);
        return new FormReportsDto
        {
            Url = result.Url,
            Count = result.Count,
            List = result.List
        };
    }

    public async Task<FormSubmissionUrlDto> GetFormSubmissionUrlAsync(string formUid)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        var result = await _koboToolboxClient.GetFormSubmissionUrlAsync(formUid);
        return new FormSubmissionUrlDto
        {
            Uid = result.Uid,
            Name = result.Name,
            DeploymentActive = result.DeploymentActive,
            Links = new SubmissionLinks
            {
                Url = result.Links.Url,
                SingleUrl = result.Links.SingleUrl,
                SingleOnceUrl = result.Links.SingleOnceUrl,
                OfflineUrl = result.Links.OfflineUrl,
                PreviewUrl = result.Links.PreviewUrl,
                IframeUrl = result.Links.IframeUrl,
                SingleIframeUrl = result.Links.SingleIframeUrl,
                SingleOnceIframeUrl = result.Links.SingleOnceIframeUrl
            }
        };
    }

    public async Task<ExportResponse> GetDownloadSubmissionsXlsDirectAsync(string formUid)
    {
        return await _koboToolboxClient.DownloadSubmissionsXlsDirectAsync(formUid);
    }

    public async Task<string> GetMealSurveyPipelineReportAsync(string fromid)
    {
        return await _koboToolboxClient.RunMealSurveyPipelineAsync(fromid);
    }

    private FormDetailsDto MapToFormDetailsDto(Dictionary<string, object> data)
    {
        // Since the structure of form details can vary, we use a flexible DTO
        return new FormDetailsDto
        {
            Data = data
        };
    }

    private List<SubmissionDto> MapToSubmissionDtos(List<Dictionary<string, object>> submissions)
    {
        var result = new List<SubmissionDto>();
        foreach (var submission in submissions)
        {
            result.Add(new SubmissionDto
            {
                Data = submission
            });
        }
        return result;
    }

    private SubmissionsWithRepeatsDto MapToSubmissionsWithRepeatsDto(Dictionary<string, object> data)
    {
        return new SubmissionsWithRepeatsDto
        {
            MainData = data.GetOrDefault("main") as Dictionary<string, object> ?? [],
            Repeats = data.GetOrDefault("repeats") as Dictionary<string, List<Dictionary<string, object>>> ?? []
        };
    }
}