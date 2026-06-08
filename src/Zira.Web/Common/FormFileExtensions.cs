using System.IO;
using Microsoft.AspNetCore.Http;
using Volo.Abp.Content;

namespace Zira.Web.Common;

public static class FormFileExtensions
{
    public static IRemoteStreamContent ToRemoteStreamContent(this IFormFile file)
    {
        var ms = new MemoryStream();
        file.CopyTo(ms);
        return new RemoteStreamContent(ms, file.FileName, file.ContentType, file.Length);
    }
}
