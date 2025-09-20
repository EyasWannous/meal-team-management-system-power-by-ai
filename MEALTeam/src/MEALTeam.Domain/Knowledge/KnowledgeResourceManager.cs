using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace MEALTeam.Knowledge;

public class KnowledgeResourceManager : DomainService
{
	private readonly IRepository<KnowledgeResource, Guid> _resourceRepository;

	public KnowledgeResourceManager(IRepository<KnowledgeResource, Guid> resourceRepository)
	{
		_resourceRepository = resourceRepository;
	}

	public async Task<KnowledgeResource> CreateAsync(
		string title,
		string? description = null,
        KnowledgeResourceType? type = null,
		string? filePath = null,
		string? tags = null)
	{
		var resource = new KnowledgeResource(
			GuidGenerator.Create(),
			title,
			description,
			type,
			filePath,
			tags
		);

		return await _resourceRepository.InsertAsync(resource);
	}

	public async Task UpdateFileAsync(Guid id, string? filePath)
	{
		var resource = await _resourceRepository.GetAsync(id);

		resource.UpdateFile(filePath);
		
		await _resourceRepository.UpdateAsync(resource);
	}

	public async Task UpdateMetaAsync(Guid id, string? description, KnowledgeResourceType? type, string? tags)
	{
        var resource = await _resourceRepository.GetAsync(id);

        resource.UpdateMeta(description, type, tags);
		
		await _resourceRepository.UpdateAsync(resource);
	}
}


