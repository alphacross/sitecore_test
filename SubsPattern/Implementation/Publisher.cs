using SubsPattern.Interfaces;

namespace SubsPattern.Implementation
{
    public class Publisher<T> : IPublisher<T> where T : class
    {
        public event Func<T, Task>? DataPushed;

        public Publisher(IEnumerable<ISubscriber<T>> subscribers)
        {
            foreach (var sub in subscribers)
            {
                DataPushed += sub.OnDataPushed;
            }
        }

        public async Task PublishData(T data)
        {
            if (DataPushed != null)
                await DataPushed.Invoke(data);
        }
    }
}
