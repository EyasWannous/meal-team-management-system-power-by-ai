using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace MEALTeam.Files;

public class LocalExportFileSaver : IExportFileSaver, ITransientDependency
{
    private readonly IWebHostEnvironment _env;

    public LocalExportFileSaver(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveAsync(Stream fileStream, string fileExtension)
    {
        var folderPath = Path.Combine(_env.WebRootPath, "exports");
        if (Directory.Exists(folderPath) is false)
        {
            Directory.CreateDirectory(folderPath);
        }

        var fileName = $"export_{Guid.NewGuid()}{fileExtension}";
        var fullPath = Path.Combine(folderPath, fileName);

        await using (var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
        {
            await fileStream.CopyToAsync(fs);
        }

        return $"/exports/{fileName}";
    }

    public async Task<Stream> GetFileAsync(string filePath)
    {
        var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"File not found at {filePath}");

        return new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
    }
}