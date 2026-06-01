using MQTTnet;

namespace simulacao_csharp_mqtt.BackEnd.Messaging;

public class MqttPublisher : IMessagePublisher
{
    private readonly IMqttClient client;

    public MqttPublisher()
    {
        var factory = new MqttClientFactory();
        client = factory.CreateMqttClient();
    }

    public async Task ConnectAsync()
    {
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("broker.hivemq.com", 1883)
            .Build();

        await client.ConnectAsync(options);
    }

    public async Task PublishAsync(string topic, string payload)
    {
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .Build();

        await client.PublishAsync(message);
    }
}
