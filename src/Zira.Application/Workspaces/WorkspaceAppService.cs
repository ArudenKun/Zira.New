using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gridify;
using Volo.Abp.Application.Dtos;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Entities.Caching;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Zira.Workspaces;

public class WorkspaceAppService : ZiraAppService, IWorkspaceAppService
{
    protected IRepository<Workspace, Guid> Repository =>
        LazyServiceProvider.LazyGetRequiredService<IRepository<Workspace, Guid>>();

    protected IIdentityUserRepository IdentityUserRepository =>
        LazyServiceProvider.LazyGetRequiredService<IIdentityUserRepository>();

    protected IEntityCache<WorkspaceDto, Guid> WorkspaceCache =>
        LazyServiceProvider.LazyGetRequiredService<IEntityCache<WorkspaceDto, Guid>>();

    protected IBlobContainer<WorkspaceBlobContainer> BlobContainer =>
        LazyServiceProvider.LazyGetRequiredService<IBlobContainer<WorkspaceBlobContainer>>();

    public Task<WorkspaceDto> GetAsync(Guid id) => WorkspaceCache.GetAsync(id);

    public async Task<IReadOnlyList<WorkspaceDto>> GetListByUserIdAsync(Guid userId)
    {
        var workspaces = await Repository.GetListAsync(x => x.Users.Any(u => u.Id == userId));
        return ObjectMapper.Map<List<Workspace>, List<WorkspaceDto>>(workspaces);
    }

    public async Task<IReadOnlyList<WorkspaceDto>> GetListAsync()
    {
        var workspaces = await Repository.GetListAsync();
        return ObjectMapper.Map<List<Workspace>, List<WorkspaceDto>>(workspaces);
    }

    public async Task<WorkspaceDto?> FindByName(string name)
    {
        var workspace = await Repository.FindAsync(x => x.Name == name);
        return workspace is null ? null : ObjectMapper.Map<Workspace, WorkspaceDto>(workspace);
    }

    public async Task<PagedResultDto<WorkspaceDto>> GetListAsync(
        PagedAndSortedResultRequestDto input
    )
    {
        var queryable = await Repository.GetQueryableAsync();
        var query = queryable
            .ApplyOrdering(input.Sorting.IsNullOrWhiteSpace() ? "Name" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var workspaces = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);
        return new PagedResultDto<WorkspaceDto>(
            totalCount,
            ObjectMapper.Map<List<Workspace>, List<WorkspaceDto>>(workspaces)
        );
    }

    public async Task<WorkspaceDto> CreateAsync(CreateUpdateWorkspaceDto input)
    {
        var workspace = ObjectMapper.Map<CreateUpdateWorkspaceDto, Workspace>(input);
        if (input.Icon is not null)
        {
            var workspaceIconId = GuidGenerator.Create();
            await BlobContainer.SaveAsync(workspaceIconId.ToString(), input.Icon.GetStream());
            workspace.IconId = workspaceIconId;
        }

        var user = await IdentityUserRepository.GetAsync(CurrentUser.GetId());
        workspace.Users.Add(user);

        await Repository.InsertAsync(workspace);
        return ObjectMapper.Map<Workspace, WorkspaceDto>(workspace);
    }

    public async Task<WorkspaceDto> UpdateAsync(Guid id, CreateUpdateWorkspaceDto input)
    {
        var workspace = await Repository.GetAsync(id);
        if (workspace.IconId is not null && input.Icon is not null)
        {
            await BlobContainer.DeleteAsync(workspace.IconId.Value.ToString());
            var workspaceIconId = GuidGenerator.Create();
            await BlobContainer.SaveAsync(workspaceIconId.ToString(), input.Icon.GetStream());
            workspace.IconId = workspaceIconId;
        }
        ObjectMapper.Map(input, workspace);
        await Repository.UpdateAsync(workspace);
        return ObjectMapper.Map<Workspace, WorkspaceDto>(workspace);
    }

    public async Task DeleteAsync(Guid id) => await Repository.DeleteAsync(id);
}
