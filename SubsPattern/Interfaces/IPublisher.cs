namespace SubsPattern.Interfaces
{
    public interface IPublisher<T> where T : class
    {
        Task PublishData(T data);
    }
}
