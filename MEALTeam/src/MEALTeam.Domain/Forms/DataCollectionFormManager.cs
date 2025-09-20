using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Forms;

public class DataCollectionFormManager : DomainService
{
    private readonly IRepository<DataCollectionForm, Guid> _formRepository;

    public DataCollectionFormManager(IRepository<DataCollectionForm, Guid> formRepository)
    {
        _formRepository = formRepository;
    }

    public async Task<DataCollectionForm> CreateAsync(
        Guid projectId,
        string formName,
        FormType formType,
        FormStatus status,
        string? description = null)
    {
        var form = new DataCollectionForm(
            GuidGenerator.Create(),
            projectId,
            formName,
            formType,
            status,
            description
        );
        
        return await _formRepository.InsertAsync(form);
    }
}



