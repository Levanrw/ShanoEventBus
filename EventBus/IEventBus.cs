namespace ShanoEventBus
{
    public interface IEventBus
    {
        Task Produce<T>(T @event,
          string key,
          TimeSpan? timeSpan = default,
           CancellationToken cancellationToken = default);
    }
}
