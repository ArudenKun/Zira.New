using Microsoft.AspNetCore.Builder;
using Zira;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("Zira.Web.csproj"); 
await builder.RunAbpModuleAsync<ZiraWebTestModule>(applicationName: "Zira.Web");

public partial class Program
{
}
