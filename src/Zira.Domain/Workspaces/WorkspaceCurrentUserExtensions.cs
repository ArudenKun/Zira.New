using System;
using Volo.Abp.Users;

namespace Zira.Workspaces;

public static class WorkspaceCurrentUserExtensions
{
    extension(ICurrentUser currentUser)
    {
        public Guid? WorkspaceId
        {
            get
            {
                var workspaceIdString = currentUser.FindClaimValue(WorkspaceClaimTypes.WorkspaceId);
                if (string.IsNullOrEmpty(workspaceIdString))
                    return null;

                if (!Guid.TryParse(workspaceIdString, out var workspaceIdGuid))
                    return null;

                return workspaceIdGuid;
            }
        }
    }
}
