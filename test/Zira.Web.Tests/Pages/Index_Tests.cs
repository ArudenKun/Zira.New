using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Zira.Pages;

[Collection(ZiraTestConsts.CollectionDefinitionName)]
public class Index_Tests : ZiraWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
