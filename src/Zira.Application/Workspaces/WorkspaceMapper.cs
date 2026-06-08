using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace Zira.Workspaces;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CreateUpdateWorkspaceDtoToWorkspaceMapper
    : ZiraMapperBase<CreateUpdateWorkspaceDto, Workspace>
{
    public override partial Workspace Map(CreateUpdateWorkspaceDto source);

    public override partial void Map(CreateUpdateWorkspaceDto source, Workspace destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class WorkspaceToWorkspaceDtoMapper : ZiraMapperBase<Workspace, WorkspaceDto>
{
    [MapPropertyFromSource(nameof(WorkspaceDto.CreatedBy))]
    public override partial WorkspaceDto Map(Workspace source);

    [MapPropertyFromSource(nameof(WorkspaceDto.CreatedBy))]
    public override partial void Map(Workspace source, WorkspaceDto destination);

    private static string MapCreatedBy(Workspace workspace) =>
        workspace.Creator?.UserName ?? string.Empty;
}
