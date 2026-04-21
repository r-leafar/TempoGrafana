

# ASP.NET Minimal API com Observabilidade (Grafana, Loki e Tempo)

Este repositório demonstra como construir uma **ASP.NET Minimal API** utilizando **.NET 10** com observabilidade completa, incluindo:

* **logs estruturados** enviados para o **Grafana Loki**
* **traces distribuídos** enviados para o **Grafana Tempo**
* coleta e roteamento via **Grafana Alloy**
* visualização centralizada no **Grafana**

---

## 📌 Tecnologias Utilizadas

* .NET 10
* ASP.NET Minimal API
* OpenTelemetry (OTLP)
* Grafana Loki
* Grafana Tempo
* Grafana Alloy
* Grafana
* Docker / Docker Compose

---

## 🧭 Arquitetura

```text
.NET API → OpenTelemetry → Grafana Alloy
                             ├── Loki (logs)
                             └── Tempo (traces)
```

---

## ▶️ Como Executar

```bash
git clone https://github.com/r-leafar/TempoGrafana.git

cd TempoGrafana/Infrastructure

docker compose up -d
```

---

## 🔍 Acessos

Após subir os containers:

* Grafana: [http://localhost:3000](http://localhost:3000)
* API: [http://localhost:8080](http://localhost:8080)

---

## ✔ O que este projeto demonstra

* envio de logs via OTLP
* envio de traces via OTLP (gRPC)
* correlação entre logs e traces
* uso de collector (Alloy) desacoplando a aplicação dos backends
* ambiente totalmente containerizado

---