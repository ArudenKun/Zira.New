using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Events;

namespace Zira.Workspaces;

public class WorkspaceEntityChangedEventHandler : ZiraEntityChangedEventHandler<Workspace>
{
    public override async Task HandleEventAsync(EntityCreatedEventData<Workspace> eventData)
    {
        await LocalEventBus.PublishAsync(
            WorkspaceDynamicEvents.Created,
            ObjectMapper.Map<Workspace, WorkspaceDto>(eventData.Entity)
        );
    }

    public override async Task HandleEventAsync(EntityUpdatedEventData<Workspace> eventData)
    {
        await LocalEventBus.PublishAsync(
            WorkspaceDynamicEvents.Updated,
            ObjectMapper.Map<Workspace, WorkspaceDto>(eventData.Entity)
        );
    }

    public override async Task HandleEventAsync(EntityDeletedEventData<Workspace> eventData)
    {
        await LocalEventBus.PublishAsync(
            WorkspaceDynamicEvents.Deleted,
            ObjectMapper.Map<Workspace, WorkspaceDto>(eventData.Entity)
        );
    }
}
