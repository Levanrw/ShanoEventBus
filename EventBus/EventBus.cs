using DotNetCore.CAP;
using DotNetCore.CAP.Internal;
using DotNetCore.CAP.Kafka;
using DotNetCore.CAP.Persistence;
using DotNetCore.CAP.Serialization;
using ShanoEventBus.Attributes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Reflection;

namespace ShanoEventBus
{
    internal class EventBus(
        IServiceProvider serviceProvider,
        ICapPublisher capPublisher,
        ILogger<EventBus> logger,
        TimeProvider timeProvider,
        IStorageInitializer storageInitializer,
        ISnowflakeId snowflakeId,
        IOptions<CapOptions> capOptions,
        ISerializer capSerializer,
        IConnectionPool connectionPool,
        IOptions<KafkaOptions> kafkaOptions
        ) : IEventBus
    {

        private static Type dbContext;


        public async Task Produce<T>(
            T @event,
            string key,
            TimeSpan? timeSpan = default,
            CancellationToken cancellationToken = default
            )
        {
            ProduceEventAttribute attribute = GetProduceEventAttribute(@event);

            string eventType = attribute.EventType;
            string topic = attribute.Topic;

            await ProducrEvent(topic, eventType, @event, key, null, timeSpan, cancellationToken);
        }

        private async Task ProducrEvent<T>(
           string topic,
           string eventType,
              T @event,
              string key,
              IDictionary<string, string>? headers = default,
              TimeSpan? timeSpan = default,
              CancellationToken cancellationToken = default
            )
        {
            try
            {
                Dictionary<string, string> headersDictionary = CreateHeaders(@event, headers, key, eventType);
                await capPublisher.PublishAsync(
                    topic,
                    @event,
                    headersDictionary,
                    cancellationToken);
            }
            catch (Exception)
            {

                throw new Exception("Something went wrong (shano)");
            }
        }

        private Dictionary<string, string> CreateHeaders<T>(
            T @event,
            IDictionary<string, string>? headers,
            string key,
            string eventType)
        {
            string traceId = (Activity.Current?.TraceId ?? ActivityTraceId.CreateRandom()).ToString();

            Dictionary<string, string> headersDictionary = headers?.ToDictionary(x => x.Key, x => x.Value) ?? [];

            headersDictionary.Add("ShanoLocalHeader", "TestHeader");

            return headersDictionary;
        }

        private static ProduceEventAttribute GetProduceEventAttribute<T>(T @event)
        {
            return @event.GetType().GetCustomAttribute<ProduceEventAttribute>();
        }
    }
}
