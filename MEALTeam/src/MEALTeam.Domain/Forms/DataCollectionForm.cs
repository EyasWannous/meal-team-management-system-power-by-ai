using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace MEALTeam.Forms;

public class DataCollectionForm : FullAuditedAggregateRoot<Guid>
{
    public string FormName { get; private set; }
    public string? Description { get; private set; }
    public FormType FormType { get; private set; }
    public FormStatus Status { get; private set; }
    public string? ExternalFormId { get; private set; } // same as Kobo FormId
    public Guid ProjectId { get; private set; }

    private DataCollectionForm() { }

    public DataCollectionForm(
        Guid id,
        Guid projectId,
        string formName,
        FormType formType,
        FormStatus status,
        string? description = null,
        string? externalFormId = null)
        : base(id)
    {
        ProjectId = Check.NotNull(projectId, nameof(projectId));
        FormName = Check.NotNullOrWhiteSpace(formName, nameof(formName));
        
        FormType = formType;
        Status = status;
        Description = description;
        ExternalFormId = externalFormId;
    }
}