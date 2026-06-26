using SubsPattern.Interfaces;
using SubsPattern.Model;
using System.Text.Json;

namespace SubsPattern.Implementation
{
    public class AnotherSubscriber : ISubscriber<DummyData>
    {
        private readonly TextWriter _output;

        public AnotherSubscriber(TextWriter output)
        {
            _output = output;
        }

        public Task OnDataPushed(DummyData data)
        {
            _output.WriteLine($"Data from {nameof(AnotherSubscriber)}: {JsonSerializer.Serialize(data)}");
            return Task.CompletedTask;
        }
    }
}
