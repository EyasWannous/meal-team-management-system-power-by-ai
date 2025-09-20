using MEALTeam.KoboToolBoxClients.DTOs;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MEALTeam.KoboToolBoxClients;

public interface IKoboToolBoxClient
{
    Task<(string? CsvContent, string? ExcelFilePath)> ExportSubmissionsAsync(ExportRequest request);
    Task<(string? CsvContent, string? FilePath)> ExportSubmissionsDirectAsync(string formUid, ExportXMLRequest request);
    Task<ExportResponse> ExportSubmissionsKoboApiAsync(string formUid, string format = "xls");
    Task<Dictionary<string, object>> GetFormDetailsAsync(string formUid);
    Task<FormReportsResponse> GetFormReportsAsync(string formUid, List<string>? reportNames = null);
    Task<List<Dictionary<string, object>>> GetJoinedSubmissionsAsync(GetSubmissionsRequest request);
    Task<List<Dictionary<string, object>>> GetSubmissionsAsync(GetSubmissionsRequest request);
    Task<Dictionary<string, object>> GetSubmissionsWithRepeatsAsync(GetSubmissionsRequest request);
    Task<List<FormInfo>> ListFormsAsync();
    Task<FormDeploymentDetails> GetFormSubmissionUrlAsync(string formUid);
    Task<ExportResponse> DownloadSubmissionsXlsDirectAsync(string formUid);
    Task<FeedbackPredictionResponse> PredictSentimentAsync(string text);
    Task<string> RunMealSurveyPipelineAsync(string formUid);
    Task<PredictionResponse> PredictSentimentForNigativeAsync(string text);
}
