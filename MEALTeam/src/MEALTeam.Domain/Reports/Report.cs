using System;
using System.IO;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Reports;

public class Report : FullAuditedAggregateRoot<Guid>
{
    public string Title { get; private set; }   
    public string? FilePath { get; private set; }
    public DateTime? GenerationDate { get; private set; }
    public Guid ProjectId { get; private set; }

    private Report() { }

    public Report(
        Guid id,
        Guid projectId,
        string title,
        string? filePath = null)
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        Title = Check.NotNullOrWhiteSpace(title, nameof(title));

        FilePath = filePath;
    }

    public void SetFilePath(string path)
    {
        FilePath = path;
        GenerationDate = DateTime.Now;
    }
}