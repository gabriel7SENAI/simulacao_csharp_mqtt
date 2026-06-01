namespace simulacao_csharp_mqtt.BackEnd.Messaging;

public interface IMessagePublisher
{
    Task ConnectAsync();
    Task PublishAsync(string topic, string payload);
}
