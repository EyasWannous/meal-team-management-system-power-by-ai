using System.IO;
using System.Threading.Tasks;

namespace MEALTeam.Files;

public interface IExportFileSaver
{
    Task<Stream> GetFileAsync(string filePath);

    /// <summary>
    /// Saves the export file stream to a web-served folder and returns a relative URL.
    /// </summary>
    /// <param name="fileStream">The stream containing the file content.</param>
    /// <param name="fileExtension">The file extension (e.g., ".xlsx").</param>
    /// <returns>A relative URL to access the saved file (e.g., "/exports/export_guid.xlsx").</returns>
    Task<string> SaveAsync(Stream fileStream, string fileExtension);
}
