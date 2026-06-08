using System;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Zira.Workspaces;

public class CurrentWorkspace : ICurrentWorkspace, ITransientDependency
{
    public virtual bool IsAvailable => Id is not null;

    public virtual Guid? Id => _currentWorkspaceAccessor.Current?.Id;

    public string? Name => _currentWorkspaceAccessor.Current?.Name;

    private readonly ICurrentWorkspaceAccessor _currentWorkspaceAccessor;

    public CurrentWorkspace(ICurrentWorkspaceAccessor currentWorkspaceAccessor) =>
        _currentWorkspaceAccessor = currentWorkspaceAccessor;

    public IDisposable Change(Guid? id, string? name = null) => SetCurrent(id, name);

    private IDisposable SetCurrent(Guid? workspaceId, string? name = null)
    {
        var parentScope = _currentWorkspaceAccessor.Current;
        _currentWorkspaceAccessor.Current = new WorkspaceInfo(workspaceId, name);

        return new DisposeAction<(ICurrentWorkspaceAccessor, WorkspaceInfo?)>(
            static state =>
            {
                var (currentTenantAccessor, parentScope) = state;
                currentTenantAccessor.Current = parentScope;
            },
            (_currentWorkspaceAccessor, parentScope)
        );
    }
}
