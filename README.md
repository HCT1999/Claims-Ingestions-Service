# Healthcare Claims Ingestion Service

High-throughput REST API for consuming and validating Medicaid claims data, streaming them directly into Apache Kafka.

## Architecture
- **API Edge:** .NET Core Web API serving as the primary ingestion gateway.
- **Event Streaming:** Apache Kafka for distributed, fault-tolerant message streaming.
- **Observability:** ServiceNow and Slack webhook integrations for anomaly detection.

## Getting Started
1. Run `dotnet restore`
2. Configure your local Kafka cluster in `appsettings.json`
3. Hit the `/api/v1/claims` endpoint with a test JSON payload.
