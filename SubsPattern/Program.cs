using Microsoft.Extensions.DependencyInjection;
using SubsPattern.Implementation;
using SubsPattern.Interfaces;
using SubsPattern.Model;

var services = new ServiceCollection();

services.AddSingleton<TextWriter>(Console.Out);
services.AddSingleton<IMassager, Massager>();
services.AddSingleton<IPublisher<DummyData>, Publisher<DummyData>>();
services.AddTransient<ISubscriber<DummyData>, DummyDataSubscriber>();
services.AddTransient<ISubscriber<DummyData>, AnotherSubscriber>();

var serviceProvider = services.BuildServiceProvider();

var massager = serviceProvider.GetRequiredService<IMassager>();
var publisher = serviceProvider.GetRequiredService<IPublisher<DummyData>>();

var dummyData = "{\"ID\":1, \"Name\":\"Dummy\"}";
var res = await massager.ProcessString(dummyData);
await publisher.PublishData(res);

//Console.ReadLine();