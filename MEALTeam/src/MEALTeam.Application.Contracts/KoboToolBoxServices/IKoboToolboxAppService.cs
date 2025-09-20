using MEALTeam.KoboToolBoxClients.DTOs;
using MEALTeam.KoboToolBoxServices.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MEALTeam.KoboToolboxServices;

public interface IKoboToolboxAppService : IApplicationService
{
    Task<List<FormInfo>> GetListFormsAsync();
    Task<FormDetailsDto> GetFormDetailsAsync(string formUid);
    Task<List<SubmissionDto>> GetSubmissionsAsync(GetSubmissionsRequest input);
    Task<List<SubmissionDto>> GetJoinedSubmissionsAsync(GetSubmissionsRequest input);
    Task<ExportResultDto> ExportSubmissionsAsync(ExportRequest input);
    Task<ExportResultDto> ExportSubmissionsDirectAsync(string formUid, ExportXMLRequestDto input);
    Task<ExportResponse> ExportSubmissionsKoboApiAsync(string formUid, string format = "xls");
    Task<FormReportsDto> GetFormReportsAsync(string formUid, List<string>? reportNames = null);
    Task<FormSubmissionUrlDto> GetFormSubmissionUrlAsync(string formUid);
    Task<ExportResponse> GetDownloadSubmissionsXlsDirectAsync(string formUid);
}