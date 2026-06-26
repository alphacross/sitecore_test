using SubsPattern.Interfaces;
using SubsPattern.Model;
using System.Text.Json;

namespace SubsPattern.Implementation
{
    public class DummyDataSubscriber : ISubscriber<DummyData>
    {
        private readonly TextWriter _output;

        public DummyDataSubscriber(TextWriter output)
        {
            _output = output;
        }

        public Task OnDataPushed(DummyData data)
        {
            _output.WriteLine($"Data received from {nameof(DummyDataSubscriber)}: {JsonSerializer.Serialize(data)}");
            return Task.CompletedTask;
        }
    }
}
