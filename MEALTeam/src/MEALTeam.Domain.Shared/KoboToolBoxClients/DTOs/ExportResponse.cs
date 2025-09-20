namespace MEALTeam.KoboToolBoxClients.DTOs;

public record ExportResponse
{
    public string? CsvContent { get; init; }
    public string? ExcelFilePath { get; init; }
}
