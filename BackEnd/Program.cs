using simulacao_csharp_mqtt.BackEnd.Messaging;
using simulacao_csharp_mqtt.BackEnd.Services;
using simulacao_csharp_mqtt.BackEnd.Sensors;

Console.Clear();

List<Sensor> sensores = [
    new SensorTemperatura("TEMP001", "Sensor Estufa"),
    new SensorUmidade("UMI001", "Sensor Solo"),
    new SensorPressao("PRE001", "Sensor Atmosférico")
];

IMessagePublisher publisher = new MqttPublisher();
SensorService service = new(publisher);

await publisher.ConnectAsync();

while (true)
{
    try
    {
        foreach (var sensor in sensores)
        {
            await service.ProcessarSensorAsync(sensor);
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex}");
    }

    await Task.Delay(5000);
}