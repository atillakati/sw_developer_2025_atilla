using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Wifi.Playlist.Application.Notifications;

namespace Wifi.Playlist.Application.Behaviors
{
    /// <summary>
    /// Pipeline-Behavior, das jeden Request (Commands und Queries) protokolliert:
    /// Start, Ende inkl. Dauer sowie Fehler.
    /// Die Meldungen werden als LogNotification veröffentlicht.
    /// Hinweis: Behaviors greifen nur bei Send(), nicht bei Publish() - keine Endlosschleife.
    /// </summary>
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IPublisher _publisher;

        public LoggingBehavior(IPublisher publisher)
        {
            _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        }

        public async Task<TResponse> Handle(TRequest request,
                                            RequestHandlerDelegate<TResponse> next,
                                            CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var stopwatch = Stopwatch.StartNew();

            await _publisher.Publish(new LogNotification($"-> {requestName} gestartet"), cancellationToken);

            try
            {
                //ruft das nächste Behavior bzw. den eigentlichen Handler auf
                var response = await next();

                await _publisher.Publish(new LogNotification(
                    $"<- {requestName} beendet ({stopwatch.ElapsedMilliseconds} ms)"), cancellationToken);
                return response;
            }
            catch (Exception ex)
            {
                await _publisher.Publish(new LogNotification(
                    $"!! {requestName} fehlgeschlagen: {ex.Message}"), cancellationToken);
                throw;
            }
        }
    }
}
