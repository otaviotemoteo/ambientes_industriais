using System;
using System.Text;
using System.Windows.Forms;
using MQTTnet;
using MQTTnet.Client;
using Newtonsoft.Json;

namespace Mqtt
{
    public partial class Form1 : Form
    {
        private IMqttClient clienteMqtt;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            // Cria o cliente MQTT
            var fabrica = new MqttFactory();
            clienteMqtt = fabrica.CreateMqttClient();

            // Evento que recebe mensagens
            clienteMqtt.ApplicationMessageReceivedAsync += eMensagem =>
            {
                // Converte mensagem para texto
                string mensagem = Encoding.UTF8.GetString(eMensagem.ApplicationMessage.Payload);

                // Converte JSON para objeto
                DadosMqtt dados = JsonConvert.DeserializeObject<DadosMqtt>(mensagem);

                // Atualiza tela
                Invoke((MethodInvoker)delegate
                {
                    lblContador.Text = dados.contador.ToString();
                    lblTemperatura.Text = dados.temperatura.ToString();
                    lblPressao.Text = dados.pressao.ToString();

                    // Adiciona ao histórico
                    string linha = $"[{DateTime.Now:HH:mm:ss}] Contador: {dados.contador} | Temperatura: {dados.temperatura} | Pressão: {dados.pressao}";
                    lstHistorico.Items.Insert(0, linha);
                });

                return System.Threading.Tasks.Task.CompletedTask;
            };

            // Configuração de conexão
            var opcoes = new MqttClientOptionsBuilder()
                .WithTcpServer(txtBroker.Text, int.Parse(txtPorta.Text))
                .Build();

            // Conecta
            await clienteMqtt.ConnectAsync(opcoes);

            // Assina o tópico
            await clienteMqtt.SubscribeAsync(txtTopico.Text);
        }

        private async void btnDesconectar_Click(object sender, EventArgs e)
        {
            if (clienteMqtt != null && clienteMqtt.IsConnected)
            {
                await clienteMqtt.DisconnectAsync();
            }
        }

        private void lblTemperatura_Click(object sender, EventArgs e)
        {

        }
    }
}
