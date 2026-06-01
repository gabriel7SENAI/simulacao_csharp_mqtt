const client = mqtt.connect("wss://broker.hivemq.com:8884/mqtt");

const container = document.getElementById("container");

// guarda último estado de cada sensor
const sensores = {};

client.on("connect", () => {
  client.subscribe("gabriel/sensores/dados");
});

client.on("message", (topic, message) => {
  const data = JSON.parse(message.toString());

  // atualiza estado
  sensores[data.SensorId] = data;

  render();
});

function render() {
  container.innerHTML = "";

  Object.values(sensores).forEach((s) => {
    container.innerHTML += `
            <div class="card">
                <b>${s.SensorId}</b><br>
                Tipo: ${s.TipoSensor}<br>
                Valor: ${s.Valor}<br>
                Data: ${s.DataHora}
            </div>
        `;
  });
}
