using Microsoft.Extensions.DependencyInjection;
using SubsPattern.Implementation;
using SubsPattern.Interfaces;
using SubsPattern.Model;

namespace SubsPattern.Test;

public class SubscriptionTest
{
    private ServiceProvider _provider = null!;
    private StringWriter _writer = null!;

    [SetUp]
    public void Setup()
    {
        var services = new ServiceCollection();
        _writer = new StringWriter();
        services.AddSingleton<TextWriter>(_writer);

        services.AddSingleton<IMassager, Massager>();
        services.AddSingleton<IPublisher<DummyData>, Publisher<DummyData>>();
        services.AddTransient<ISubscriber<DummyData>, DummyDataSubscriber>();
        services.AddTransient<ISubscriber<DummyData>, AnotherSubscriber>();
        _provider = services.BuildServiceProvider();
    }

    [Test]
    public async Task TestMessageSerialize()
    {
        var massager = _provider.GetRequiredService<IMassager>();
        var jsonString = "{\"ID\":1, \"Name\":\"Test\"}";
        var res = await massager.ProcessString(jsonString);
        Assert.That(res.ID, Is.EqualTo(1));
        Assert.That(res.Name, Is.EqualTo("Test"));
    }

    [Test]
    public async Task TestSubscribeReceive()
    {
        var publisher = _provider.GetRequiredService<IPublisher<DummyData>>();
        var massager = _provider.GetRequiredService<IMassager>();


        var jsonString = "{\"ID\":1, \"Name\":\"Test\"}";
        var res = await massager.ProcessString(jsonString);
        await publisher.PublishData(res);

        Assert.IsTrue(_writer.ToString().Contains(nameof(DummyDataSubscriber)));
        Assert.IsTrue(_writer.ToString().Contains(nameof(AnotherSubscriber)));
    }

    [TearDown]
    public void TearDown()
    {
        _provider.Dispose();
        _writer.Dispose();
    }
}