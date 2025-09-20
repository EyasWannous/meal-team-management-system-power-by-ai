using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Knowledge;

public class KnowledgeResource : FullAuditedAggregateRoot<Guid>
{
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public KnowledgeResourceType? Type { get; private set; } //TODO: nullable?
    public string? FilePath { get; private set; }
    public string? Tags { get; private set; } //TODO

    private KnowledgeResource() { }

    public KnowledgeResource(
        Guid id,
        string title,
        string? description = null,
        KnowledgeResourceType? type = null,
        string? filePath = null,
        string? tags = null)
        : base(id)
    {
        SetTitle(title);
        Description = description;
        Type = type;
        FilePath = filePath;
        Tags = tags;
    }

    public void SetTitle(string title)
    {
        Title = Check.NotNullOrWhiteSpace(title, nameof(title));
    }

    public void UpdateFile(string? filePath)
    {
        FilePath = filePath;
    }

    public void UpdateMeta(string? description, KnowledgeResourceType? type, string? tags)
    {
        Description = description;
        Type = type;
        Tags = tags;
    }
}
