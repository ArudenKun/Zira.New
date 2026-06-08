using System;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Security.Claims;

namespace Zira.Workspaces;

public class WorkspaceClaimsPrincipalContributor : IAbpClaimsPrincipalContributor
{
    public async Task ContributeAsync(AbpClaimsPrincipalContributorContext context)
    {
        var identity = context.ClaimsPrincipal.Identities.FirstOrDefault();
        if (identity is null)
            return;

        var userId = identity.FindUserId();
        if (userId is null)
            return;

        var identityUserRepository = context.GetRequiredService<IIdentityUserRepository>();
        var user = await identityUserRepository.FindAsync(userId.Value);

        var workspaceId = user?.GetProperty<Guid?>(
            WorkspaceIdentityUserObjectExtensionConsts.WorkspaceIdPropertyName
        );

        if (workspaceId != null)
        {
            identity.AddIfNotContains(
                new Claim(WorkspaceClaimTypes.WorkspaceId, workspaceId.Value.ToString())
            );
        }
    }
}
