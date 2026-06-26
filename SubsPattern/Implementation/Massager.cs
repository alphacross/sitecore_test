using SubsPattern.Interfaces;
using SubsPattern.Model;
using System.Text.Json;

namespace SubsPattern.Implementation
{
    public class Massager : IMassager
    {
        public async Task<DummyData> ProcessString(string data)
        {
            return await Task.FromResult(JsonSerializer.Deserialize<DummyData>(data) ?? throw new InvalidDataException("Invalid data format"));
        }
    }
}
