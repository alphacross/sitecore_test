namespace SubsPattern.Interfaces
{
    public interface ISubscriber<T> where T : class
    {
        Task OnDataPushed(T data);
    }
}
