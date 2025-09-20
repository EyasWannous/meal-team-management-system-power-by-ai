using MEALTeam.Files;
using MEALTeam.KoboToolBoxClients;
using MEALTeam.KoboToolBoxClients.DTOs;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace MEALTeam.KoboToolboxClients;

public class KoboToolBoxClient : IDisposable, ITransientDependency, IKoboToolBoxClient
{
    private readonly HttpClient _fastApiClient;
    private readonly HttpClient _koboApiClient;
    private readonly IExportFileSaver _fileSaver;
    private readonly KoboToolBoxOptions _koboToolBoxOptions;

    private bool _disposed;

    public KoboToolBoxClient(IOptions<KoboToolBoxOptions> options, IExportFileSaver fileSaver)
    {
        _koboToolBoxOptions = options.Value;

        _fastApiClient = new HttpClient { BaseAddress = new Uri(_koboToolBoxOptions.KoboServerBaseUrl) };
        _fastApiClient.DefaultRequestHeaders.Add("X-API-KEY", _koboToolBoxOptions.ApiKey);
        _fastApiClient.Timeout = TimeSpan.FromMinutes(5); // Increase timeout for large responses

        _koboApiClient = new HttpClient { BaseAddress = new Uri(_koboToolBoxOptions.KoboApiBaseUrl.TrimEnd('/')) };
        _koboApiClient.DefaultRequestHeaders.Add("Authorization", $"Token {_koboToolBoxOptions.Token}");
        _koboApiClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _koboApiClient.Timeout = TimeSpan.FromMinutes(5);
        _fileSaver = fileSaver;
    }

    public async Task<List<FormInfo>> ListFormsAsync()
    {
        var response = await _fastApiClient.GetAsync($"/forms/list");

        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to list forms: {content}");

        return JsonSerializer.Deserialize<List<FormInfo>>(content)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize response");
    }

    public async Task<Dictionary<string, object>> GetFormDetailsAsync(string formUid)
    {
        var response = await _fastApiClient.GetAsync($"/forms/details?form_uid={Uri.EscapeDataString(formUid)}");
        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get form details: {content}");

        return JsonSerializer.Deserialize<Dictionary<string, object>>(content)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize response");
    }

    public async Task<List<Dictionary<string, object>>> GetSubmissionsAsync(GetSubmissionsRequest request)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _fastApiClient.PostAsync("/forms/submissions", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get submissions: {responseContent}");

        return JsonSerializer.Deserialize<List<Dictionary<string, object>>>(responseContent)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize response");
    }

    public async Task<Dictionary<string, object>> GetSubmissionsWithRepeatsAsync(GetSubmissionsRequest request)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _fastApiClient.PostAsync("/forms/submissions/with-repeats", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get submissions with repeats: {responseContent}");

        return JsonSerializer.Deserialize<Dictionary<string, object>>(responseContent)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize response");
    }

    public async Task<List<Dictionary<string, object>>> GetJoinedSubmissionsAsync(GetSubmissionsRequest request)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _fastApiClient.PostAsync("/forms/submissions/joined", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get joined submissions: {responseContent}");

        return JsonSerializer.Deserialize<List<Dictionary<string, object>>>(responseContent)
        ?? throw new KoboToolboxApiException(500, "Failed to deserialize response");
    }

    public async Task<(string? CsvContent, string? ExcelFilePath)> ExportSubmissionsAsync(ExportRequest request)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _fastApiClient.PostAsync("/forms/export", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to export submissions: {responseContent}");

        if (request.Format is "csv")
        {
            var jsonResponse = JsonSerializer.Deserialize<Dictionary<string, string>>(responseContent);
            return (jsonResponse?["csv"], null);
        }

        else if (request.Format is "excel")
        {
            //var tempFilePath = Path.Combine(Path.GetTempPath(), $"submissions_{Guid.NewGuid()}.xlsx");

            //await using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
            //{
            //    await response.Content.CopyToAsync(fileStream);
            //}

            //return (null, tempFilePath);

            var fileStream = await response.Content.ReadAsStreamAsync();
            var url = await _fileSaver.SaveAsync(fileStream, ".xlsx");
            return (null, url);
        }

        throw new KoboToolboxApiException(400, "Invalid format. Use 'csv' or 'excel'.");
    }

    public async Task<ExportResponse> ExportSubmissionsKoboApiAsync(string formUid, string format = "xls")
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid));

        var payload = new
        {
            type = format,                       // required: csv, xls, kml, etc.
            fields_from_all_versions = true,   // include old fields or not
            group_sep = "/",                    // how to separate group names
            hierarchy_in_labels = true,        // whether to show hierarchy in labels
            lang = "_xml",                  // "For this asset must be either '_default' or '_xml'"
            multiple_select = "both",         // "Must be either 'both', 'details' or 'summary'"
            include_media_url = true,
            source = $"{_koboToolBoxOptions.KoboApiBaseUrl}/api/v2/assets/{formUid}/exports/"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json"
        );

        var createResponse = await _koboApiClient.PostAsync($"/api/v2/assets/{formUid}/exports/", content);

        var createJson = await createResponse.Content.ReadAsStringAsync();

        if (!createResponse.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)createResponse.StatusCode, $"Failed to create export: {createJson}");

        var job = JsonSerializer.Deserialize<ExportJob>(createJson)
                  ?? throw new KoboToolboxApiException(500, "Failed to parse export creation response");

        // Step 2: Poll for status
        ExportJob statusJob;
        int attempts = 0;
        const int maxAttempts = 20;
        while (true)
        {
            await Task.Delay(2000);
            var statusResponse = await _koboApiClient.GetAsync($"/api/v2/assets/{formUid}/exports/{job.Uid}/");
            var statusJson = await statusResponse.Content.ReadAsStringAsync();

            if (!statusResponse.IsSuccessStatusCode)
                throw new KoboToolboxApiException((int)statusResponse.StatusCode, $"Failed to check export status: {statusJson}");

            statusJob = JsonSerializer.Deserialize<ExportJob>(statusJson)
                        ?? throw new KoboToolboxApiException(500, "Failed to parse export status");

            if (statusJob.Status is "complete") break;
            if (statusJob.Status is "error")
                throw new KoboToolboxApiException(500, $"Export failed: {JsonSerializer.Serialize(statusJob.Messages)}");

            attempts++;
            if (attempts >= maxAttempts)
                throw new KoboToolboxApiException(408, "Export timed out.");
        }

        // Step 3: Download result
        if (string.IsNullOrEmpty(statusJob.Result))
            throw new KoboToolboxApiException(500, "No result file in export.");

        var resultUri = new Uri(statusJob.Result);
        var downloadResponse = await _koboApiClient.GetAsync(resultUri.AbsolutePath);

        if (!downloadResponse.IsSuccessStatusCode)
        {
            var err = await downloadResponse.Content.ReadAsStringAsync();
            throw new KoboToolboxApiException((int)downloadResponse.StatusCode, $"Failed to download file: {err}");
        }

        //var ext = Path.GetExtension(resultUri.AbsolutePath);
        //var tempFile = Path.Combine(Path.GetTempPath(), $"submissions_{formUid}_{DateTime.Now:yyyyMMddHHmmss}{ext}");

        //await using (var fs = new FileStream(tempFile, FileMode.Create, FileAccess.Write))
        //{
        //    await downloadResponse.Content.CopyToAsync(fs);
        //}

        var ext = Path.GetExtension(resultUri.AbsolutePath);
        var fileStream = await downloadResponse.Content.ReadAsStreamAsync();
        var url = await _fileSaver.SaveAsync(fileStream, ext);

        return new ExportResponse { ExcelFilePath = url };
    }

    public async Task<(string? CsvContent, string? FilePath)> ExportSubmissionsDirectAsync(string formUid, ExportXMLRequest request)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        var job = await CreateSubmissionsExportAsync(formUid, request);

        ExportJob statusJob;
        int attempts = 0;
        const int maxAttempts = 10; // 5 minutes at 1s intervals
        while (true)
        {
            await Task.Delay(1000); // Wait 1 second between polls
            statusJob = await GetExportStatusAsync(formUid, job.Uid);

            if (statusJob.Status == "complete")
                break;

            if (statusJob.Status == "error")
                throw new KoboToolboxApiException(500, $"Export failed: {JsonSerializer.Serialize(statusJob.Messages)}");

            attempts++;
            if (attempts > maxAttempts)
                throw new KoboToolboxApiException(408, "Export processing timeout.");
        }

        // Download the result
        if (string.IsNullOrEmpty(statusJob.Result))
            throw new KoboToolboxApiException(500, "Export completed but no result URL provided.");

        var resultUri = new Uri(statusJob.Result);

        var response = await _koboApiClient.GetAsync(resultUri.AbsolutePath);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to download export: {responseContent}");

        string? csvContent = null;
        string? filePath = null;
        string type = statusJob.Data.Type.ToLowerInvariant();

        if (type == "csv")
        {
            csvContent = await response.Content.ReadAsStringAsync();
        }
        else
        {

            //string ext = Path.GetExtension(resultUri.AbsolutePath);
            //if (string.IsNullOrEmpty(ext))
            //    ext = type == "xls" || type == "xlsx" ? ".xlsx" : ".zip"; // Fallback for other types like zip

            //var tempFilePath = Path.Combine(Path.GetTempPath(), $"submissions_{formUid}_{DateTime.Now:yyyyMMddHHmmss}{ext}");
            //await using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
            //{
            //    await response.Content.CopyToAsync(fileStream);
            //}
            //filePath = tempFilePath;

            string ext = Path.GetExtension(resultUri.AbsolutePath);
            if (string.IsNullOrEmpty(ext))
                ext = type == "xls" || type == "xlsx" ? ".xlsx" : ".zip";

            var fileStream = await response.Content.ReadAsStreamAsync();
            filePath = await _fileSaver.SaveAsync(fileStream, ext);
        }

        return (csvContent, filePath);
    }

    public async Task<FormReportsResponse> GetFormReportsAsync(string formUid, List<string>? reportNames = null)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        var query = reportNames != null && reportNames.Count > 0
            ? $"?names={Uri.EscapeDataString(string.Join(",", reportNames))}"
            : string.Empty;

        var response = await _koboApiClient.GetAsync($"/api/v2/assets/{Uri.EscapeDataString(formUid)}/reports/{query}");
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get reports: {responseContent}");

        return JsonSerializer.Deserialize<FormReportsResponse>(responseContent)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize response");
    }

    public async Task<FormDeploymentDetails> GetFormSubmissionUrlAsync(string formUid)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        var response = await _koboApiClient.GetAsync($"/api/v2/assets/{Uri.EscapeDataString(formUid)}/");
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get form submission URLs: {responseContent}");

        var result = JsonSerializer.Deserialize<FormDeploymentDetails>(responseContent);
        if (result is null)
            throw new KoboToolboxApiException(500, "Failed to deserialize response");

        if (!result.DeploymentActive)
            throw new KoboToolboxApiException(400, "Form is not deployed or active for data collection.");

        if (result.Links is null || string.IsNullOrEmpty(result.Links.Url))
            throw new KoboToolboxApiException(500, "Submission URLs not found in response.");

        return result;
    }

    public async Task<ExportResponse> DownloadSubmissionsXlsDirectAsync(string formUid)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid));

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/v2/assets/{Uri.EscapeDataString(formUid)}.xls");

        // Mimic browser headers to satisfy KoboToolbox
        request.Headers.Accept.Clear();
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xhtml+xml"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml") { Quality = 0.9 });
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("image/avif"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("image/webp"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("image/apng"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*") { Quality = 0.8 });
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/signed-exchange") { Parameters = { new NameValueHeaderValue("v", "b3") }, Quality = 0.7 });

        var response = await _koboApiClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to download XLS: {err}");
        }

        //var tempFilePath = Path.Combine(
        //    Path.GetTempPath(),
        //    $"submissions_{formUid}_{DateTime.Now:yyyyMMddHHmmss}.xls"
        //);

        //await using (var fs = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
        //{
        //    await response.Content.CopyToAsync(fs);
        //}

        var fileStream = await response.Content.ReadAsStreamAsync();
        var url = await _fileSaver.SaveAsync(fileStream, ".xls");

        return new ExportResponse { ExcelFilePath = url };
    }

    public async Task<FeedbackPredictionResponse> PredictSentimentAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentNullException(nameof(text), "Text cannot be null or empty.");

        var payload = new
        {
            text = text
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _fastApiClient.PostAsync("/feedback/predict", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to predict sentiment: {responseContent}");

        var predictions = JsonSerializer.Deserialize<List<FeedbackPredictionResponse>>(responseContent)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize prediction response");

        return predictions.FirstOrDefault()
            ?? throw new KoboToolboxApiException(500, "Empty prediction response");
    }

    public async Task<string> RunMealSurveyPipelineAsync(string formUid)
    {
        if (string.IsNullOrWhiteSpace(formUid))
            throw new ArgumentNullException(nameof(formUid), "Form UID cannot be null or empty.");

        try
        {
            // Step 1: Export CSV using ExportSubmissionsKoboApiAsync
            var csvExport = await ExportSubmissionsKoboApiAsync(formUid, "csv");
            if (string.IsNullOrEmpty(csvExport.ExcelFilePath))
                throw new KoboToolboxApiException(500, "Failed to export CSV file.");

            // Step 2: Export XLS form using DownloadSubmissionsXlsDirectAsync
            var xlsExport = await DownloadSubmissionsXlsDirectAsync(formUid);
            if (string.IsNullOrEmpty(xlsExport.ExcelFilePath))
                throw new KoboToolboxApiException(500, "Failed to export XLS form.");

            // Step 3: Get files from the server
            var csvFile = await _fileSaver.GetFileAsync(csvExport.ExcelFilePath);
            var xlsFile = await _fileSaver.GetFileAsync(xlsExport.ExcelFilePath);

            // Step 4: Prepare multipart form data for FastAPI
            using var form = new MultipartFormDataContent();

            var csvContent = new StreamContent(csvFile);
            csvContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/csv");
            form.Add(csvContent, "raw_csv", "survey_data.csv");

            var xlsContent = new StreamContent(xlsFile);
            xlsContent.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.ms-excel");
            form.Add(xlsContent, "xlsform", "survey_form.xls");

            // Step 5: Call the /run-pipeline-file/ endpoint
            var pipelineResponse = await _fastApiClient.PostAsync("/analysis/run-pipeline-file/", form);

            if (!pipelineResponse.IsSuccessStatusCode)
            {
                var errorContent = await pipelineResponse.Content.ReadAsStringAsync();
                throw new KoboToolboxApiException((int)pipelineResponse.StatusCode, $"Failed to run pipeline: {errorContent}");
            }

            // Step 6: Save the report file directly from the response stream
            // The endpoint returns a FileResponse, so we can read the stream directly
            using var reportStream = await pipelineResponse.Content.ReadAsStreamAsync();
            var reportUrl = await _fileSaver.SaveAsync(reportStream, ".md");

            return reportUrl;
        }
        catch (Exception ex)
        {
            throw new KoboToolboxApiException(500, $"MEAL survey pipeline execution failed: {ex.Message}");
        }
    }


    public async Task<PredictionResponse> PredictSentimentForNigativeAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentNullException(nameof(text), "Text cannot be null or empty.");

        var payload = new
        {
            text = text
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _fastApiClient.PostAsync("/feedback/predict/urgency", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to predict sentiment: {responseContent}");

        var predictions = JsonSerializer.Deserialize<PredictionResponse>(responseContent)
            ?? throw new KoboToolboxApiException(500, "Failed to deserialize prediction response");

        return predictions ?? throw new KoboToolboxApiException(500, "Empty prediction response");
    }

    private async Task<ExportJob> CreateSubmissionsExportAsync(string formUid, ExportXMLRequest request)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _koboApiClient.PostAsync($"/api/v2/assets/{Uri.EscapeDataString(formUid)}/exports/", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to create export: {responseContent}");

        return JsonSerializer.Deserialize<ExportJob>(responseContent)
               ?? throw new KoboToolboxApiException(500, "Failed to deserialize export creation response");
    }

    private async Task<ExportJob> GetExportStatusAsync(string formUid, string exportUid)
    {
        var response = await _koboApiClient.GetAsync($"/api/v2/assets/{Uri.EscapeDataString(formUid)}/exports/{Uri.EscapeDataString(exportUid)}/");
        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new KoboToolboxApiException((int)response.StatusCode, $"Failed to get export status: {content}");

        return JsonSerializer.Deserialize<ExportJob>(content)
               ?? throw new KoboToolboxApiException(500, "Failed to deserialize export status response");
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _fastApiClient.Dispose();
            _koboApiClient.Dispose();
            _disposed = true;
        }
    }
}

// Helper class to deserialize the FastAPI response
public class PipelineResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("arabic_report_markdown")]
    public string ArabicReportMarkdown { get; set; }

    // You can add other fields like 'insight_payload' if you need them later
}