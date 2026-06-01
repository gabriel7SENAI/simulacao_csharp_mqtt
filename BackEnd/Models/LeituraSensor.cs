namespace simulacao_csharp_mqtt.BackEnd.Models;

public class LeituraSensor
{
    public string? SensorId { get; set; }
    public string? TipoSensor { get; set; }
    public double Valor { get; set; }
    public DateTime DataHora { get; set; }
}
