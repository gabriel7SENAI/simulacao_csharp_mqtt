using simulacao_csharp_mqtt.BackEnd.Messaging;
using simulacao_csharp_mqtt.BackEnd.Sensors;
using simulacao_csharp_mqtt.BackEnd.Models;
using System.Text.Json;

namespace simulacao_csharp_mqtt.BackEnd.Services;

public class SensorService
{
    private readonly IMessagePublisher publisher;

    public SensorService(IMessagePublisher publisher)
    {
        this.publisher = publisher;
    }

    public async Task ProcessarSensorAsync(Sensor sensor)
    {
        LeituraSensor leitura = sensor.GerarLeitura();

        string json =
            JsonSerializer.Serialize(leitura);

        await publisher.PublishAsync(
            "gabriel/sensores/dados",
            json);
    }
}
