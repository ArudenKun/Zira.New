using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Zira.Workspaces;

public interface IWorkspaceAppService
    : ICrudAppService<WorkspaceDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateWorkspaceDto>
{
    Task<IReadOnlyList<WorkspaceDto>> GetListByUserIdAsync(Guid userId);
    Task<IReadOnlyList<WorkspaceDto>> GetListAsync();
    Task<WorkspaceDto?> FindByName(string name);
}
