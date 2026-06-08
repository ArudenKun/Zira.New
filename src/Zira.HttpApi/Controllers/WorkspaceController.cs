using System;
using System.Net.ServerSentEvents;
using System.Threading;
using System.Threading.Channels;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.EventBus;
using Zira.Workspaces;

namespace Zira.Controllers;

[ControllerName("Workspace")]
[Route("api/workspaces")]
public class WorkspaceController : ZiraController
{
    [HttpGet("events")]
    public IResult GetEvents(CancellationToken cancellationToken)
    {
        var channel = Channel.CreateUnbounded<SseItem<WorkspaceDto>>(
            new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = true,
                AllowSynchronousContinuations = true,
            }
        );

        var createdSubscription = LocalEventBus.Subscribe(
            WorkspaceDynamicEvents.Created,
            new ActionEventHandler<DynamicEventData>(async eventData =>
                await channel.Writer.WriteAsync(
                    new SseItem<WorkspaceDto>(
                        eventData.Data.As<WorkspaceDto>(),
                        eventData.EventName
                    ),
                    cancellationToken
                )
            )
        );

        var updatedSubscription = LocalEventBus.Subscribe(
            WorkspaceDynamicEvents.Updated,
            new ActionEventHandler<DynamicEventData>(async eventData =>
                await channel.Writer.WriteAsync(
                    new SseItem<WorkspaceDto>(
                        eventData.Data.As<WorkspaceDto>(),
                        eventData.EventName
                    ),
                    cancellationToken
                )
            )
        );
        var deletedSubscription = LocalEventBus.Subscribe(
            WorkspaceDynamicEvents.Deleted,
            new ActionEventHandler<DynamicEventData>(async eventData =>
                await channel.Writer.WriteAsync(
                    new SseItem<WorkspaceDto>(
                        eventData.Data.As<WorkspaceDto>(),
                        eventData.EventName
                    ),
                    cancellationToken
                )
            )
        );

        cancellationToken.Register(() =>
        {
            createdSubscription.Dispose();
            updatedSubscription.Dispose();
            deletedSubscription.Dispose();
            channel.Writer.Complete();
        });
        return TypedResults.ServerSentEvents(channel.Reader.ReadAllAsync(cancellationToken));
    }
}
