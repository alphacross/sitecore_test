using SubsPattern.Model;

namespace SubsPattern.Interfaces
{
    public interface IMassager
    {
        Task<DummyData> ProcessString(string data);
    }
}
