using simulacao_csharp_mqtt.BackEnd.Models;

namespace simulacao_csharp_mqtt.BackEnd.Sensors;

public class SensorUmidade : Sensor
{
    private readonly Random random = new();

    public SensorUmidade(string id, string nome) : base(id, nome) { }

    public override LeituraSensor GerarLeitura()
    {
        return new LeituraSensor
        {
            SensorId = Id,
            TipoSensor = "Umidade",
            Valor = random.Next(30, 90),
            DataHora = DateTime.Now
        };
    }
}
