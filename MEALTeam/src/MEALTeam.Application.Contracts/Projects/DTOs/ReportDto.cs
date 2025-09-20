using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace MEALTeam.Projects.DTOs;
public class ReportDto : AuditedEntityDto<Guid>
{
    public string Title { get; private set; }
    public string? FilePath { get; private set; }
    public DateTime? GenerationDate { get; private set; }
    public Guid ProjectId { get; private set; }
}
