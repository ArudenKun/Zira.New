using System;
using Volo.Abp;

namespace Zira.Workspaces;

public static class CurrentWorkspaceExtensions
{
    public static Guid GetId(this ICurrentWorkspace currentWorkspace) =>
        currentWorkspace.Id ?? throw new AbpException("Current Workspace is not available.");
}
