using simulacao_csharp_mqtt.BackEnd.Models;

namespace simulacao_csharp_mqtt.BackEnd.Sensors;

public class SensorTemperatura : Sensor
{
    private readonly Random random = new();

    public SensorTemperatura(string id, string nome) : base(id, nome) { }

    public override LeituraSensor GerarLeitura()
    {
        return new LeituraSensor
        {
            SensorId = Id,
            TipoSensor = "Temperatura",
            Valor = random.Next(15, 40),
            DataHora = DateTime.Now
        };
    }
}
