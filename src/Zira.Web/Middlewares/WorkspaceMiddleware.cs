using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Middleware;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Users;
using Zira.Workspaces;

namespace Zira.Web.Middlewares;

public class WorkspaceMiddleware : AbpMiddlewareBase, ITransientDependency
{
    public override async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
    {
        var currentUser = httpContext.RequestServices.GetRequiredService<ICurrentUser>();
        if (currentUser.IsAuthenticated)
        {
            var currentWorkspace =
                httpContext.RequestServices.GetRequiredService<ICurrentWorkspace>();
            var workspaceId = currentUser.WorkspaceId;
            var workspaceName = currentUser.FindClaimValue(WorkspaceClaimTypes.WorkspaceName);
            currentWorkspace.Change(workspaceId, workspaceName);
        }
        await next(httpContext);
    }
}
