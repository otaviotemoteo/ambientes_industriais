# Integração de Sistemas em Ambientes Industriais

Sistema MQTT com publicador Python (simulador de sensor) e assinante C# (sistema supervisório).

## Publicador - Python

### Pré-requisitos
- Python 3.x

### Instalação
```bash
pip install paho-mqtt
```

### Execução
```bash
cd publicador-python
python publicador.py
```

Envia dados JSON a cada 2 segundos: `{"contador", "temperatura", "pressao"}`

Para encerrar: `Ctrl + C`

### Configuração
Edite as variáveis no topo do `publicador.py`:
- `broker` — IP do broker MQTT
- `porta` — porta (padrão 1883)
- `topico` — tópico MQTT (use um tópico exclusivo para não conflitar com outros alunos)

---

## Assinante - C# (Windows Forms)

### Pré-requisitos
- Visual Studio 2019 ou 2022
- .NET Framework 4.8

### Instalação
1. Abra `assinante-csharp/Mqtt.sln` no Visual Studio
2. Abra o **Console do Gerenciador de Pacotes** (Ferramentas → Gerenciador de Pacotes do NuGet → Console do Gerenciador de Pacotes)
3. Execute:
```
Install-Package MQTTnet -Version 4.3.7.1207
Install-Package Newtonsoft.Json
```

### Execução
1. Compile com `Ctrl+Shift+B`
2. Execute com `F5`
3. Preencha: Broker (IP), Porta (1883), Tópico (mesmo do publicador)
4. Clique em **Conectar**

Os dados aparecem em tempo real nos labels e no histórico de leituras.