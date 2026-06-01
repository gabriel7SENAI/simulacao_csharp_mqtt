using simulacao_csharp_mqtt.BackEnd.Models;

namespace simulacao_csharp_mqtt.BackEnd.Sensors;

public abstract class Sensor
{
    public string Id { get; private set; }
    public string Nome { get; private set; }

    protected Sensor(string id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public abstract LeituraSensor GerarLeitura();
}
