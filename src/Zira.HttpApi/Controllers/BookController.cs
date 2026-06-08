using System.Net.ServerSentEvents;
using System.Threading;
using System.Threading.Channels;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.EventBus;
using Zira.Books;

namespace Zira.Controllers;

[ControllerName("Book")]
[Route("api/books")]
public class BookController : ZiraController
{
    [HttpGet("events")]
    public IResult GetEvents(CancellationToken cancellationToken)
    {
        var channel = Channel.CreateUnbounded<SseItem<BookDto>>(
            new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = true,
                AllowSynchronousContinuations = true,
            }
        );

        var subscription = LocalEventBus.Subscribe(
            "Book.DynamicEvents",
            new ActionEventHandler<DynamicEventData>(async eventData =>
            {
                await channel.Writer.WriteAsync(
                    new SseItem<BookDto>((BookDto)eventData.Data),
                    cancellationToken
                );
            })
        );

        cancellationToken.Register(() =>
        {
            subscription.Dispose();
            channel.Writer.Complete();
        });
        return TypedResults.ServerSentEvents(channel.Reader.ReadAllAsync(cancellationToken));
    }
}
